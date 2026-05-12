using System;
using System.Collections.Generic;
using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.QHold;
using System.Linq;
using System.Data;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.DirectoryServices.ActiveDirectory;
using DocumentFormat.OpenXml.VariantTypes;
//using DocumentFormat.OpenXml.Drawing.Charts;


namespace VDEM.Lib.BusinessLogic.QHold
{
    public class GetQHoldListBL : BusinessLogicBC
    {
        public GetQHoldListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        /// <summary>
        /// Business logic to fetch Vehicle data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle data</returns>


        public int GetIQHoldList(ref GetIQHoldListIP ip, ref GetIQHoldListOP op)
        {

            int rc = 0;
            string errorMessage = string.Empty;
            op.QHoldApplication = new List<VEHICLE>();
            DataTable tmpVehDetails = new DataTable();
            string vinList = string.Join("','", ip.VIN);
            string suffixes = string.Join("', '", ip.SUFFIX_CD.Select(s => s.Substring(0, 2)));
            string colors = string.Join("', '", ip.COLOR_CD);
            string models = string.Join("', '", ip.MODEL_NAME);
            string brands = string.Join("', '", ip.BRAND_NAME);
            if (ip.selectedValue == "ByVinDetail")
            {

                string whereCondtn = $"where VIN IN ('{vinList}')";
                string whereCondition = $"where V.VIN IN ('{vinList}')";
                string whereCond = $"where R.VIN IN ('{vinList}')";

                string SqlQuery = @"
                    WITH VehStatus AS (
                    SELECT V.PK_ID, M.MODEL_NAME, V.VIN, V.BODY_NO, V.ASSEMBLY_SEQ_NO, V.SUFFIX_CD, E.ENGINE_NAME, 
                           V.COLOR_CD, B.BRAND_NAME, NULL AS UPDATE_ON, SH.SCANNED_DATE,
                           ROW_NUMBER() OVER (PARTITION BY V.VIN ORDER BY SH.SCANNED_DATE DESC) AS rn, L.LINE_NAME,VW.MANUAL_CD
                    FROM TB_R_VEHICLE V
                    LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(V.MODEL_CD, '-', '')
                    LEFT JOIN TB_M_SUFFIX_MASTER S on S.VEHICLE_SUFFIX_CODE = V.SUFFIX_CD  and S.PK_ID_KATASHIKI = KM1.PK_ID
                    LEFT JOIN TB_M_MODEL_MASTER M ON S.PK_ID_MODEL = M.PK_ID
                    LEFT JOIN TB_M_BRAND_NAME B ON S.PK_ID_BRAND_NAME = B.PK_ID
                    LEFT JOIN TB_R_VEH_PR_SCAN_HIST SH ON V.PK_ID = SH.PK_ID_VEHICLE
                    LEFT JOIN TB_M_LINE_MASTER L ON SH.PK_ID_LINE = L.PK_ID
                    LEFT JOIN TB_M_ENGINE_TYPE E ON S.PK_ID_ENGINE_TYPE = E.PK_ID
                    LEFT JOIN VW_R_VEHICLE VW ON V.VIN = VW.VIN AND S.VEHICLE_SUFFIX_CODE = VW.SUFFIX_CD
                    " + whereCondition + @"
                    UNION ALL
                
                    SELECT R.PK_ID, M.MODEL_NAME, R.VIN, R.BODY_NO, R.ASSEMBLY_SEQ_NO, R.SUFFIX_CD, E.ENGINE_NAME, 
                           R.COLOR_CD, B.BRAND_NAME, R.UPDATE_ON, NULL AS SCANNED_DATE,
                           ROW_NUMBER() OVER (PARTITION BY R.VIN ORDER BY R.UPDATE_ON DESC) AS rn, NULL AS LINE_NAME,VW.MANUAL_CD
                    FROM TB_R0_VEHICLE R
                    LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(R.MODEL_CD, '-', '')
                    LEFT JOIN TB_M_SUFFIX_MASTER S on S.VEHICLE_SUFFIX_CODE = R.SUFFIX_CD  and S.PK_ID_KATASHIKI = KM1.PK_ID
                    LEFT JOIN TB_M_MODEL_MASTER M ON S.PK_ID_MODEL = M.PK_ID
                    LEFT JOIN TB_M_BRAND_NAME B ON S.PK_ID_BRAND_NAME = B.PK_ID
                    LEFT JOIN TB_R_VEH_PR_SCAN_HIST SH ON R.PK_ID = SH.PK_ID_VEHICLE
                    LEFT JOIN TB_M_ENGINE_TYPE E ON S.PK_ID_ENGINE_TYPE = E.PK_ID
                    LEFT JOIN VW_R_VEHICLE VW ON R.VIN = VW.VIN AND S.VEHICLE_SUFFIX_CODE = VW.SUFFIX_CD
                    " + whereCond + @"
                )
                SELECT PK_ID, MODEL_NAME, VIN, BODY_NO, ASSEMBLY_SEQ_NO, SUFFIX_CD, ENGINE_NAME, COLOR_CD, BRAND_NAME, 
                       UPDATE_ON, SCANNED_DATE, LINE_NAME, MANUAL_CD
                FROM VehStatus
                WHERE rn = 1
                ORDER BY COALESCE(SCANNED_DATE, UPDATE_ON) DESC";



                rc = dbc.SelectQuery(ref errorMessage, SqlQuery, ref tmpVehDetails);


                ProcessQueryRes(ref tmpVehDetails, ref op, rc, ip.VIN);
            }
            
            else if (ip.selectedValue == "ByModelDetail")
            {
                DateTime toDate = DateTime.Parse(ip.TO_DATE);
                string whereCondtn = $"where S.PK_ID_PLANT = {ip.PLANT} AND S.PK_ID_MODEL IN ('{models}') and S.PK_ID_BRAND_NAME IN ('{brands}') " +
                    $"and V.SUFFIX_CD IN ('{suffixes}') and V.COLOR_CD IN ('{colors}')" +
                    $" AND V.CREATED_DATE >= '{ip.FROM_DATE:yyyy-MM-dd}' and V.CREATED_DATE < '{toDate.AddDays(1):yyyy-MM-dd}'";

                string SqlQuery = @"
                WITH VehStatus AS(
                SELECT V.PK_ID, M.MODEL_NAME, V.VIN, V.BODY_NO, V.ASSEMBLY_SEQ_NO,SUFFIX_CD,E.ENGINE_NAME, 
                COLOR_CD, B.BRAND_NAME, UPDATE_ON,
                SH.SCANNED_DATE,ROW_NUMBER() OVER (PARTITION BY V.PK_ID ORDER BY SH.SCANNED_DATE DESC) AS RN, L.LINE_NAME, V.MANUAL_CD 
                FROM VW_R_VEHICLE V
                LEFT JOIN TB_R_VEH_PR_SCAN_HIST SH ON V.PK_ID = SH.PK_ID_VEHICLE
                --LEFT JOIN TB_M_SUFFIX_MASTER S ON V.SUFFIX_CD = S.VEHICLE_SUFFIX_CODE
                LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(V.MODEL_CD, '-', '')
                LEFT JOIN TB_M_SUFFIX_MASTER S on S.VEHICLE_SUFFIX_CODE = V.SUFFIX_CD  and S.PK_ID_KATASHIKI = KM1.PK_ID
                LEFT JOIN TB_M_MODEL_MASTER M ON S.PK_ID_MODEL = M.PK_ID
                LEFT JOIN TB_M_BRAND_NAME B ON S.PK_ID_BRAND_NAME = B.PK_ID
                LEFT JOIN TB_M_PLANT_MASTER P ON S.PK_ID_PLANT = P.PK_ID
                LEFT JOIN TB_M_LINE_MASTER L ON SH.PK_ID_LINE = L.PK_ID
                LEFT JOIN TB_M_ENGINE_TYPE E ON S.PK_ID_ENGINE_TYPE = E.PK_ID
                " + whereCondtn + @")
                SELECT PK_ID, MODEL_NAME, VIN, BODY_NO, ASSEMBLY_SEQ_NO, SUFFIX_CD, ENGINE_NAME, COLOR_CD, BRAND_NAME, UPDATE_ON, SCANNED_DATE, LINE_NAME, MANUAL_CD
                FROM VehStatus WHERE RN = 1";
                rc = dbc.SelectQuery(ref errorMessage, SqlQuery, ref tmpVehDetails);
                ProcessQueryRes(ref tmpVehDetails, ref op, rc);
            }
            else if (ip.selectedValue == "ByAssyModelDetail")
            {
                string whereCondtn = $"where S.PK_ID_PLANT = {ip.PLANT} AND VIN BETWEEN '{ip.START_VIN_NO}' AND '{ip.END_VIN_NO}' " +
                    $"AND ASSEMBLY_SEQ_NO BETWEEN {ip.START_ASSY_NO} AND {ip.END_ASSY_NO} AND S.PK_ID_MODEL IN ('{models}')" +
                    $" AND S.PK_ID_BRAND_NAME IN ('{brands}') AND V.SUFFIX_CD IN ('{suffixes}') AND V.COLOR_CD IN ('{colors}')";

                string SqlQuery = @"
                WITH VehStatus AS(
                SELECT V.PK_ID, M.MODEL_NAME, V.VIN, V.BODY_NO, V.ASSEMBLY_SEQ_NO,SUFFIX_CD,E.ENGINE_NAME, 
                COLOR_CD, B.BRAND_NAME, UPDATE_ON,
                SH.SCANNED_DATE, ROW_NUMBER() OVER (PARTITION BY V.PK_ID ORDER BY SH.SCANNED_DATE DESC) AS RN, L.LINE_NAME, V.MANUAL_CD 
                FROM VW_R_VEHICLE V
                LEFT JOIN TB_R_VEH_PR_SCAN_HIST SH ON V.PK_ID = SH.PK_ID_VEHICLE
                LEFT JOIN TB_M_KATASHIKI_MASTER KM1 ON REPLACE(KM1.KATASHIKI_CD, '-', '') = REPLACE(V.MODEL_CD, '-', '')
                LEFT JOIN TB_M_SUFFIX_MASTER S on S.VEHICLE_SUFFIX_CODE = V.SUFFIX_CD  and S.PK_ID_KATASHIKI = KM1.PK_ID
                LEFT JOIN TB_M_MODEL_MASTER M ON S.PK_ID_MODEL = M.PK_ID
                LEFT JOIN TB_M_BRAND_NAME B ON S.PK_ID_BRAND_NAME = B.PK_ID
                LEFT JOIN TB_M_PLANT_MASTER P ON S.PK_ID_PLANT = P.PK_ID
                LEFT JOIN TB_M_LINE_MASTER L ON SH.PK_ID_LINE = L.PK_ID
                LEFT JOIN TB_M_ENGINE_TYPE E ON S.PK_ID_ENGINE_TYPE = E.PK_ID
                " + whereCondtn + @")
                SELECT PK_ID, MODEL_NAME, VIN, BODY_NO, ASSEMBLY_SEQ_NO, SUFFIX_CD, ENGINE_NAME, COLOR_CD, BRAND_NAME, UPDATE_ON, SCANNED_DATE, LINE_NAME, MANUAL_CD
                FROM VehStatus WHERE RN = 1";
                rc = dbc.SelectQuery(ref errorMessage, SqlQuery, ref tmpVehDetails);
                ProcessQueryRes(ref tmpVehDetails, ref op, rc);
            }
            else
            {
                return rc;
            }
            
            Console.WriteLine($"Total rows added: {op.QHoldApplication.Count}");
            return rc;
        }
        public void ProcessQueryRes(ref DataTable tmpVehDetails, ref GetIQHoldListOP op, int rc, List<string> vins = null, decimal? startAssyno = null, decimal? endAssyno = null)
        {
            HashSet<string> existingVins = new HashSet<string>();
            if (rc >= 1 && tmpVehDetails.Rows.Count > 0)
            {
                foreach (DataRow row in tmpVehDetails.Rows)
                {
                    try
                    {
                        //decimal assemblySeqNo = row["ASSEMBLY_SEQ_NO"] != DBNull.Value ? (decimal)row["ASSEMBLY_SEQ_NO"] : 0;
                        VEHICLE tmpveh = new VEHICLE();

                        //tmpveh.VIN = row["VIN"].ToString();
                        tmpveh.VIN = row["VIN"] != DBNull.Value ? row["VIN"].ToString() : null;
                        tmpveh.PK_ID = (decimal)row["PK_ID"];
                        tmpveh.MODEL_NAME = row["MODEL_NAME"] != DBNull.Value ? row["MODEL_NAME"].ToString() : null;
                        tmpveh.BODY_NO = row["BODY_NO"] != DBNull.Value ? row["BODY_NO"].ToString() : null;
                        tmpveh.ASSEMBLY_SEQ_NO = row["ASSEMBLY_SEQ_NO"] != DBNull.Value ? ((decimal)row["ASSEMBLY_SEQ_NO"]) : 0;
                        tmpveh.SUFFIX_CD = row["SUFFIX_CD"] != DBNull.Value ? row["SUFFIX_CD"].ToString() : null;
                        tmpveh.ENGINE_NAME = row["ENGINE_NAME"] != DBNull.Value ? row["ENGINE_NAME"].ToString() : null;
                        tmpveh.COLOR_CD = row["COLOR_CD"] != DBNull.Value ? row["COLOR_CD"].ToString() : null;
                        tmpveh.BRAND_NAME = row["BRAND_NAME"] != DBNull.Value ? row["BRAND_NAME"].ToString() : null;
                        tmpveh.UPDATE_ON = row["UPDATE_ON"] != DBNull.Value ? (DateTime?)row["UPDATE_ON"] : null;
                        tmpveh.SCANNED_DATE = row["SCANNED_DATE"] != DBNull.Value ? (DateTime?)row["SCANNED_DATE"] : null;
                        //tmpveh.Console.WriteLine($"Bound ASSEMBLY_SEQ_NO: {assemblySeqNo}");
                        if(row["SCANNED_DATE"] != DBNull.Value)
                        {
                            tmpveh.LINE_NAME = row["LINE_NAME"].ToString();
                            tmpveh.SCANNED_DATE = row["SCANNED_DATE"] != DBNull.Value ? (DateTime?)row["SCANNED_DATE"] : null;
                            string combinedData = $"{tmpveh.LINE_NAME}: {tmpveh.SCANNED_DATE.Value.ToString("dd-MM-yyyy HH:mm:ss")}";
                        }
                        string suffix = tmpveh.SUFFIX_CD ?? "";
                        string manual = row["MANUAL_CD"] != DBNull.Value ? row["MANUAL_CD"].ToString() : "";
                        string combinedCode = suffix + manual;
                        combinedCode = combinedCode.Replace("#", ""); // Remove # if present
                        tmpveh.SUFFIX_CD = combinedCode;
                        Console.WriteLine($"Processing Row: {tmpveh.PK_ID}, {tmpveh.MODEL_NAME}, {tmpveh.VIN},{tmpveh.BODY_NO}, {tmpveh.ASSEMBLY_SEQ_NO}, {tmpveh.SUFFIX_CD}, {tmpveh.ENGINE_NAME},{tmpveh.COLOR_CD}, {tmpveh.BRAND_NAME}, {tmpveh.UPDATE_ON}, {tmpveh.SCANNED_DATE}, {tmpveh.LINE_NAME}, {tmpveh.MANUAL_CD}");
                        existingVins.Add(tmpveh.VIN);

                        op.QHoldApplication.Add(tmpveh);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing row: {ex.Message}");
                    }
                }
            }
            if(vins != null && vins.Count > 0)
            {
                foreach(string vin in vins)
                {
                    if (!existingVins.Contains(vin))
                    {
                        VEHICLE tmpveh = new VEHICLE
                        {
                            VIN = vin,
                            PK_ID = 0, 
                            MODEL_NAME = null,
                            BODY_NO = null,
                            ASSEMBLY_SEQ_NO = 0,
                            SUFFIX_CD = null,
                            ENGINE_NAME = null,
                            COLOR_CD = null,
                            BRAND_NAME = null,
                            UPDATE_ON = null,
                            SCANNED_DATE = null,
                            LINE_NAME = null,
                            MANUAL_CD = null,
                        };

                        op.QHoldApplication.Add(tmpveh);
                        Console.WriteLine($"Processed missing VIN: {vin}");
                    }
                }
            }
            //else if(rc == 0 && startAssyno.HasValue && endAssyno.HasValue)
            //{
            //    VEHICLE tmpveh = new VEHICLE
            //    {
            //        START_ASSY_NO = startAssyno.Value,
            //        END_ASSY_NO = endAssyno.Value
            //    };
            //    op.QHoldApplication.Add(tmpveh);
            //}
           
        }
    }

}
