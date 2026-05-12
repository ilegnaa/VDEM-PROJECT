using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemMappingMaster;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System;
using DocumentFormat.OpenXml.Spreadsheet;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class GetCheckItemMappingMasterBL : BusinessLogicBC
    {
        public GetCheckItemMappingMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data for CheckItem Mapping
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for CheckItem Mapping</returns>
        public int GetCheckItemMappingMaster(ref GetCheckItemMappingMasterIP ip, ref GetCheckItemMappingMasterOP op)
        {
            DataTable tmpSfxColor = new DataTable();
            string Query = @"
               select SM.VEHICLE_SUFFIX_CODE,MC.PK_ID,MC.VEHICLE_COLOR_CODE from TB_M_MODEL_COLOR MC
               LEFT JOIN TB_M_SUFFIX_MASTER SM ON SM.PK_ID=MC.PK_ID_SUFFIX ORDER BY SM.VEHICLE_SUFFIX_CODE";
            rc = dbc.ExecuteSql(ref errorMessage, Query, ref tmpSfxColor);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpSfxColor.Rows != null && tmpSfxColor.Rows.Count > 0)
            {
                foreach (DataRow row in tmpSfxColor.Rows)
                {
                    SfxColor_Master tmp = new SfxColor_Master();
                    tmp.VEHICLE_SUFFIX_CODE = row["VEHICLE_SUFFIX_CODE"].ToString();
                    tmp.PK_ID = row["PK_ID"].ToString();
                    tmp.VEHICLE_COLOR_CODE = row["VEHICLE_COLOR_CODE"].ToString();
                    op.Sfxcolor.Add(tmp);
                }
            }
            
            List<TB_M_SCHEDULE> scheduledata = new List<TB_M_SCHEDULE>();
            List<TB_M_MODEL_COLOR> tmpModelColor = new List<TB_M_MODEL_COLOR>();
            List<Modifiedbydata> tmpModifiedvalues = new List<Modifiedbydata>();
            whereCondition = " Where PK_ID > 0 order by VEHICLE_COLOR_CODE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModelColor);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelColorMaster = tmpModelColor;

            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_DIVISION_MASTER> tmpDivision = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivision);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivision;

            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by MODEL_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpModel;
            
            List<TB_M_BRAND_NAME> tmpBrand = new List<TB_M_BRAND_NAME>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by BRAND_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpBrand);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.brandMaster = tmpBrand;

            List<TB_M_SCHEDULE> tmpSchedule = new List<TB_M_SCHEDULE>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSchedule);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.scheduleMaster = tmpSchedule;

            DataTable tmpdropSchedule = new DataTable();
            string Query1 = @"
               select SH.PK_ID,DRM.DEFECT_RESP_SHOP_CD,PM.PROCESS_CODE,SH.SCHEDULE_YEAR,SH.SCHEDULE_SEQUENCE,SH.PK_ID_DIVISION,SH.PK_ID_MODEL,SH.PK_ID_PROCESS from TB_M_SCHEDULE SH 
               LEFT JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID=SH.PK_ID_PROCESS
               LEFT JOIN TB_M_DIVISION_MASTER DM ON DM.PK_ID=SH.PK_ID_DIVISION
               LEFT JOIN TB_M_DEFECT_RESP_MASTER  DRM ON DRM.PK_ID=DM.PK_ID_DEFECT_RESP_SHOP WHERE SH.SCHEDULE_IMPLIMENT_DATE IS NOT NULL";
            rc = dbc.ExecuteSql(ref errorMessage, Query1, ref tmpdropSchedule);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpdropSchedule.Rows != null && tmpdropSchedule.Rows.Count > 0)
            {
                op.dropSchedule = new List<dropSchedule>();
                foreach (DataRow row in tmpdropSchedule.Rows)
                {
                    dropSchedule tmp = new dropSchedule();
                    tmp.PK_ID = row["PK_ID"].ToString();
                    tmp.DEFECT_RESP_SHOP_CD = row["DEFECT_RESP_SHOP_CD"].ToString();
                    tmp.PROCESS_CODE = row["PROCESS_CODE"].ToString();
                    tmp.SCHEDULE_YEAR = row["SCHEDULE_YEAR"].ToString();
                    tmp.SCHEDULE_SEQUENCE = row["SCHEDULE_SEQUENCE"].ToString();
                    tmp.PK_ID_DIVISION = row["PK_ID_DIVISION"].ToString();
                    tmp.PK_ID_MODEL = row["PK_ID_MODEL"].ToString();
                    tmp.PK_ID_PROCESS = row["PK_ID_PROCESS"].ToString();
                    op.dropSchedule.Add(tmp);
                }
            }


            DataTable tmpData = new DataTable();
            string SqlQuery = @"SELECT KM.PK_ID,KM.PK_ID_PLANT,KM.PK_ID_MODEL,KM.PK_ID_KATASHIKI,KM.IS_ACTIVE,ET.ENGINE_NAME,BN.BRAND_NAME, SMT.SEAT_NAME,
                        TT.TRANSMISSION_NAME,HT.HANDLE_NAME,FT.FUEL_NAME,GT.GRADE_NAME,DS.DESTINATION_NAME,EMT.EMISSION_NAME,DT.DRIVE_NAME, KM.VEHICLE_SUFFIX_CODE
                        FROM TB_M_SUFFIX_MASTER KM
                        LEFT JOIN TB_M_ENGINE_TYPE ET ON ET.PK_ID = KM.PK_ID_ENGINE_TYPE
                        LEFT JOIN TB_M_BRAND_NAME BN ON BN.PK_ID = KM.PK_ID_BRAND_NAME
                        LEFT JOIN TB_M_TRANSMISSION_TYPE TT ON TT.PK_ID = KM.PK_ID_TRANSMISSION_TYPE
                        LEFT JOIN TB_M_HANDLE_TYPE HT ON HT.PK_ID = KM.PK_ID_HANDLE_TYPE
                        LEFT JOIN TB_M_FUEL_TYPE FT ON FT.PK_ID = KM.PK_ID_FUEL_TYPE
                        LEFT JOIN TB_M_GRADE_TYPE GT ON GT.PK_ID = KM.PK_ID_GRADE_TYPE
                        LEFT JOIN TB_M_DESTINATION DS ON DS.PK_ID = KM.PK_ID_DESTINATION
                        LEFT JOIN TB_M_EMISSION_TYPE EMT ON EMT.PK_ID = KM.PK_ID_EMISSION_TYPE
                        LEFT JOIN TB_M_SEAT_MASTER SMT ON SMT.PK_ID = KM.PK_ID_SEAT_TYPE
                        LEFT JOIN TB_M_DRIVE_TYPE DT ON DT.PK_ID = KM.PK_ID_DRIVE_TYPE where KM.IS_ACTIVE = 1";
            log.Info("whereCondition :  " + SqlQuery);
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpData);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpData.Rows != null && tmpData.Rows.Count > 0)
            {
                foreach (DataRow row in tmpData.Rows)
                {
                    SUFFIX_MASTER_NEW tmpkt = new SUFFIX_MASTER_NEW();
                    tmpkt.PK_ID = (decimal)row["PK_ID"];
                    tmpkt.PK_ID_PLANT = (decimal)row["PK_ID_PLANT"];
                    tmpkt.PK_ID_MODEL = (decimal)row["PK_ID_MODEL"];
                    tmpkt.PK_ID_KATASHIKI = (decimal)row["PK_ID_KATASHIKI"];
                    tmpkt.IS_ACTIVE = (bool)row["IS_ACTIVE"];
                    tmpkt.VEHICLE_SUFFIX_CODE = row["VEHICLE_SUFFIX_CODE"].ToString();
                    tmpkt.ENGINE_TYPE = row["ENGINE_NAME"].ToString();
                    tmpkt.TRANSMISSION_TYPE = row["TRANSMISSION_NAME"].ToString();
                    tmpkt.DRIVE_TYPE = row["DRIVE_NAME"].ToString();
                    tmpkt.HANDLE_TYPE = row["HANDLE_NAME"].ToString();
                    tmpkt.BRAND_NAME = row["BRAND_NAME"].ToString();
                    tmpkt.FUEL_NAME = row["FUEL_NAME"].ToString();
                    tmpkt.GRADE_NAME = row["GRADE_NAME"].ToString();
                    tmpkt.DESTINATION_NAME = row["DESTINATION_NAME"].ToString();
                    tmpkt.SEAT_NAME = row["SEAT_NAME"].ToString();
                    tmpkt.EMISSION_NAME = row["EMISSION_NAME"].ToString();
                    op.SuffixData.Add(tmpkt);
                }
            }

            List<TB_M_KATASHIKI_MASTER> tmpKatashiki = new List<TB_M_KATASHIKI_MASTER>();
            whereCondition = " Where PK_ID > 0  and IS_ACTIVE = 1 order by KATASHIKI_CD ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpKatashiki);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.katashikiMaster = tmpKatashiki;

            List<TB_M_SUFFIX_MASTER> tmpSuffix = new List<TB_M_SUFFIX_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE=1 order by VEHICLE_SUFFIX_CODE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSuffix);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.suffixMaster = tmpSuffix;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DISPLAY_SEQUENCE ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 AND PROCESS_CATEGORY = 'Inspection Process' order by PROCESS_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMaster = tmpProcess;

            List<TB_M_AREA_MASTER> tmpArea = new List<TB_M_AREA_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by AREA_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpArea);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMaster = tmpArea;

            List<TB_M_AREA_MAIN> tmpAreaMan = new List<TB_M_AREA_MAIN>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by AREA_MAIN_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaMan);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMainMaster = tmpAreaMan;

            List<TB_M_INSP_CHECKITEM> tmpInspchekItem = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = " Where PK_ID > 0 order by VEHICLE_INSPECTION_CHECK_ITEM ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspchekItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.checkItemMaster = tmpInspchekItem;

            List<TB_M_MANUAL_SFX_MAP> tmpManual = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0 order by VEHICLE_MANUAL_CODE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpManual);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.manualMaster = tmpManual;

            List<TB_M_MANUAL_SFX_MAP> tmpMan = new List<TB_M_MANUAL_SFX_MAP>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE=1 order by VEHICLE_MANUAL_CODE ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMan);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            foreach (var item in tmpMan)
            {
                item.VEHICLE_MANUAL_CODE = tmpSuffix.FirstOrDefault(x => x.PK_ID == item.PK_ID_SUFFIX).VEHICLE_SUFFIX_CODE + item.VEHICLE_MANUAL_CODE;
            }

            op.tmpMaster = tmpMan.OrderBy(x=>x.VEHICLE_MANUAL_CODE).ToList();

            if (ip.isSchedule)
            {
                DataTable Omodifieddata = new DataTable();
                string strQuerynew = @"
                SELECT DISTINCT 
                    sfx.PK_ID_MODEL,
                    PM.PK_ID,
                    CASE 
                        WHEN sfx.END_SCHEDULE_PK_ID = " + ip.PK_ID_SCHEDULE + @" THEN sfx.UPDATE_BY
                        WHEN sfx.START_SCHEDULE_PK_ID = " + ip.PK_ID_SCHEDULE + @" THEN sfx.CREATED_BY
                        ELSE NULL
                    END AS MODIFIED_BY
                FROM TB_M_CHECK_ITEM_SFX_PR_MAP sfx
                JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = sfx.PK_ID_PROCESS
                WHERE sfx.START_SCHEDULE_PK_ID = " + ip.PK_ID_SCHEDULE + @" 
                   OR sfx.END_SCHEDULE_PK_ID = " + ip.PK_ID_SCHEDULE;

                rc = dbc.ExecuteSql(ref errorMessage, strQuerynew, ref Omodifieddata);
                if (rc < 0)
                {
                    log.Error("Error: " + errorMessage);
                    op.returnValue = rc;
                    op.returnMessage = errorMessage;
                    return rc;
                }
                if (Omodifieddata.Rows.Count > 0)
                {
                    foreach (DataRow row in Omodifieddata.Rows)
                    {
                        Modifiedbydata data = new Modifiedbydata();
                        data.PK_ID_MODEL = Convert.ToDecimal(row["PK_ID_MODEL"]);
                        data.PK_ID_PROCESS = Convert.ToDecimal(row["PK_ID"]);
                        data.MODIFIED_BY = row["MODIFIED_BY"].ToString();
                        tmpModifiedvalues.Add(data);
                    }
                    op.IsScheduleModified = true;
                }
                op.Modifedbydata = tmpModifiedvalues;
            }

            return rc;
        }
    }
}
