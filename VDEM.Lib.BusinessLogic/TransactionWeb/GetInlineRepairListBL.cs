using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.TransactionWeb;

namespace VDEM.Lib.BusinessLogic.TransactionWeb
{
    public class GetInlineRepairListBL:BusinessLogicBC
    {
        public GetInlineRepairListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }
        public int GetInlineRepairList(ref GetInlineRepairListIP ip, ref GetInlineRepairListOP op)
        {
            DataTable tmpInlineRepair = new DataTable();
            string wherecondition1 = "";
            string wherecondition2 = "";
            StringBuilder LineScanquery = new StringBuilder();
            StringBuilder LineScanquery1 = new StringBuilder();
            StringBuilder VehicleScanQuery = new StringBuilder();
            if (ip.IsVehicledetail)
            {
                if (ip.Body_No.Trim() != "")
                {
                    List<TB_R_VEHICLE> tmpvehicle = new List<TB_R_VEHICLE>();
                    whereCondition = "Where BODY_NO='" + ip.Body_No + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (tmpvehicle.Count > 0)
                    {
                        op.VehicleDetails.VIN = tmpvehicle.Select(x => x.VIN).ToList();
                    }
                    List<TB_R_SUBASSEMBLY> tmpsubassy = new List<TB_R_SUBASSEMBLY>();
                    whereCondition = "Where BODY_NO='" + ip.Body_No + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassy);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                    if (tmpsubassy.Count > 0)
                    {
                        op.VehicleDetails.SUBASSY = tmpsubassy.Select(x => x.SUB_ASSEMBLY_PART_NUMBER).ToList();
                    }
                }
                if(ip.Body_No.Trim() == "" && ip.Subassyno.Trim() != "")
                {
                    List<TB_R_SUBASSEMBLY> tmpsubassy = new List<TB_R_SUBASSEMBLY>();
                    whereCondition = "Where SUB_ASSEMBLY_PART_NUMBER ='" + ip.Subassyno + "' OR SUB_ASSY_QR_CODE='" + ip.Subassyno + "'";
                    rc = dbc.Select(ref errorMessage, whereCondition, ref tmpsubassy);
                    if (rc < 0)
                    {
                        log.Error("Error:" + errorMessage);
                        op.returnMessage = errorMessage;
                        op.returnValue = rc;
                        return rc;
                    }
                     op.IsSubassyExists = tmpsubassy.Count > 0 ? true : false;
                }
            }
            else
            {
                if (ip.Scantype != "Vehicle" && ip.Scantype != "SubAssy")
                {
                    whereCondition = "";
                    if (!string.IsNullOrEmpty(ip.plantName) && ip.plantName != "ALL")
                    {
                        LineScanquery.Append(" AND DM.PK_ID_PLANT=" + ip.plantName + " ");
                    }
                    if (!string.IsNullOrEmpty(ip.division) && ip.division != "ALL")
                    {
                        LineScanquery.Append(" AND DM.PK_ID=" + ip.division + " ");
                    }
                    if (!string.IsNullOrEmpty(ip.line) && ip.line != "ALL")
                    {
                        LineScanquery.Append(" AND LM.PK_ID=" + ip.line + " ");
                    }
                    whereCondition = LineScanquery.ToString();
                    if (ip.processid[0] != "ALL" && ip.line!="ALL")
                    {
                        List<string> tmpprocess = ip.processid;
                        string PK_ID = string.Join(",", tmpprocess);
                        LineScanquery1.Append(" AND VDH.PK_ID_PROCESS in (" + PK_ID + ") ");
                    }
                    if (ip.defect != "ALL")
                    {
                        if (ip.defect == "Declaration")
                        {
                            LineScanquery1.Append(" AND VDH.DECLARATION_TYPE in (4,7,9)");
                        }
                        else
                        {
                            LineScanquery1.Append(" AND VDH.DECLARATION_TYPE in (1,2,3)");
                        }
                    }
                    if (ip.status != "ALL")
                    {
                        LineScanquery1.Append(" AND VDD.REINSPECTION_DECISION='" + ip.status + "' ");
                    }
                    if (ip.shift != "ALL")
                    {
                        LineScanquery1.Append(" AND VDH.DEFECT_NO like'%" + ip.shift + "%'");
                    }
                    if (!string.IsNullOrEmpty(ip.Body_No) && (ip.VIN == "ALL" || ip.Subassyno == "ALL"))
                    {
                        List<TB_R_VEHICLE> tmpvehicle = new List<TB_R_VEHICLE>();
                        string con = "Where BODY_NO='" + ip.Body_No + "'";
                        rc = dbc.Select(ref errorMessage, con, ref tmpvehicle);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        string PK_ID = string.Join(",", tmpvehicle.Where(x => x.KAKU_STATUS == false).Select(x => x.PK_ID).ToList());
                        LineScanquery1.Append(PK_ID != "" ? " AND VDH.PK_ID_VEHICLE in (" + PK_ID + ") " : "");
                        List<TB_R_SUBASSEMBLY> tmpsubassy = new List<TB_R_SUBASSEMBLY>();
                        con = "Where BODY_NO='" + ip.Body_No + "'";
                        rc = dbc.Select(ref errorMessage, con, ref tmpsubassy);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        string PK_ID_SUB = string.Join(",", tmpsubassy.Select(x => x.PK_ID).ToList());
                        LineScanquery1.Append(PK_ID_SUB != "" ? " OR VDH.PK_ID_SUBASSEMBLY in (" + PK_ID_SUB + ") " : "");
                    }
                    if (ip.VIN != "ALL")
                    {
                        List<TB_R_VEHICLE> tmpvehicle = new List<TB_R_VEHICLE>();
                        string con = "Where VIN='" + ip.VIN + "'";
                        rc = dbc.Select(ref errorMessage, con, ref tmpvehicle);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        LineScanquery1.Append(" AND VDH.PK_ID_VEHICLE=" + tmpvehicle[0].PK_ID);
                    }
                    if (ip.Subassyno != "ALL")
                    {
                        List<TB_R_SUBASSEMBLY> tmpsub = new List<TB_R_SUBASSEMBLY>();
                        string con = "Where SUB_ASSEMBLY_PART_NUMBER='" + ip.Subassyno + "' OR SUB_ASSY_QR_CODE='"+ ip.Subassyno + "'";
                        rc = dbc.Select(ref errorMessage, con, ref tmpsub);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        LineScanquery1.Append(" AND VDH.PK_ID_SUBASSEMBLY=" + tmpsub[0].PK_ID);
                    }
                    wherecondition1 = LineScanquery1.ToString();
                }
                else if (ip.Scantype == "SubAssy")
                {
                    if (ip.VIN != "ALL" || ip.VIN != "")
                    {
                        List<TB_R_SUBASSEMBLY> tmpvehicle = new List<TB_R_SUBASSEMBLY>();
                        whereCondition = "Where SUB_ASSEMBLY_PART_NUMBER='" + ip.VIN + "'";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        LineScanquery1.Append( " AND VDH.PK_ID_SUBASSEMBLY=" + tmpvehicle[0].PK_ID);

                        if (tmpvehicle[0].PK_ID_VEHICLE != 0)
                        {
                            LineScanquery1.Append(" and VDH.PK_ID_VEHICLE IN (SELECT PK_ID FROM TB_R_VEHICLE WHERE PK_ID= " + tmpvehicle[0].PK_ID_VEHICLE+" AND KAKU_STATUS=0)");
                        }
                    }
                    if (!string.IsNullOrEmpty(ip.shop) && ip.shop != "ALL")
                    {
                        VehicleScanQuery.Append(" AND DefectDecision.PK_ID_RESP_SHOP=" + ip.shop);
                    }
                    if (!string.IsNullOrEmpty(ip.status) && ip.status != "ALL")
                    {
                        VehicleScanQuery.Append(" AND DefectDecision.REINSPECTION_DECISION='" + ip.status + "' ");
                    }
                    wherecondition1 = LineScanquery1.ToString();
                    wherecondition2 = VehicleScanQuery.ToString();
                    whereCondition = "";
                }
                else
                {
                    if (ip.VIN != "ALL" || ip.VIN != "")
                    {
                        List<TB_R_VEHICLE> tmpvehicle = new List<TB_R_VEHICLE>();
                        whereCondition = "Where VIN='" + ip.VIN + "'";
                        rc = dbc.Select(ref errorMessage, whereCondition, ref tmpvehicle);
                        if (rc < 0)
                        {
                            log.Error("Error:" + errorMessage);
                            op.returnMessage = errorMessage;
                            op.returnValue = rc;
                            return rc;
                        }
                        wherecondition1 = " AND VDH.PK_ID_VEHICLE=" + tmpvehicle[0].PK_ID;
                    }
                    if (!string.IsNullOrEmpty(ip.shop) && ip.shop != "ALL")
                    {
                        VehicleScanQuery.Append(" AND DefectDecision.PK_ID_RESP_SHOP=" + ip.shop);
                    }
                    if (!string.IsNullOrEmpty(ip.status) && ip.status != "ALL")
                    {
                        VehicleScanQuery.Append(" AND DefectDecision.REINSPECTION_DECISION='" + ip.status+"' ");
                    }
                    wherecondition2 = VehicleScanQuery.ToString();
                    whereCondition = "";
                }
                StringBuilder query = new StringBuilder();
                string defectDecisionWhere = (ip.Scantype == "SubAssy" || ip.IsSubLine)
                                                ? "VDH.DEFECT_NO IS NOT NULL AND VDH.PK_ID > 0"
                                                : ip.Scantype == "Vehicle" || (ip.Scantype != "Vehicle" && ip.Scantype != "SubAssy" &&(!string.IsNullOrEmpty(ip.Body_No) || ip.VIN != "ALL" || ip.Subassyno != "ALL")) ? "VDH.DEFECT_NO IS NOT NULL AND VDH.PK_ID_VEHICLE IN (SELECT PK_ID FROM TB_R_VEHICLE WHERE KAKU_STATUS = 0) " : "VDH.DEFECT_NO IS NOT NULL AND VDH.PK_ID_VEHICLE IN (SELECT PK_ID FROM TB_R_VEHICLE WHERE KAKU_STATUS = 0)  OR (VDH.PK_ID_VEHICLE IS NULL AND PK_ID_SUBASSEMBLY IS NOT NULL AND PK_ID_SUBASSEMBLY <>0) ";

                string vinSelect = (ip.Scantype == "SubAssy" || ip.IsSubLine)
                                ? "ISNULL(RVEH.VIN,'') AS VIN, ISNULL(RV.SUB_ASSEMBLY_PART_NUMBER,'') AS SUB_ASSEMBLY_PART_NUMBER,"
                                : "ISNULL(RV.VIN,'') AS VIN, ISNULL(RVEH.SUB_ASSEMBLY_PART_NUMBER,'') AS SUB_ASSEMBLY_PART_NUMBER,";

                string joinPart = (ip.Scantype == "SubAssy" || ip.IsSubLine)
                                    ? @"LEFT JOIN TB_R_SUBASSEMBLY RV ON RV.PK_ID = VDH.PK_ID_SUBASSEMBLY
                                        LEFT JOIN TB_R_VEHICLE RVEH ON RVEH.PK_ID = RV.PK_ID_VEHICLE
                                        LEFT JOIN TB_M_KATASHIKI_MASTER KM ON KM.KATASHIKI_CD = REPLACE(RV.KATASHIKI_CD,'-','')
                                        LEFT JOIN TB_M_SUFFIX_MASTER SM1 
                                            ON RV.SUFFIX_CD = SM1.VEHICLE_SUFFIX_CODE AND KM.PK_ID = SM1.PK_ID_KATASHIKI
                                        LEFT JOIN TB_M_SUFFIX_MASTER SM2
                                            ON (RV.KATASHIKI_CD IS NULL OR LTRIM(RTRIM(RV.KATASHIKI_CD)) = '') AND RV.SUFFIX_CD = SM2.VEHICLE_SUFFIX_CODE"
                                    : @"LEFT JOIN TB_R_VEHICLE RV ON RV.PK_ID = VDH.PK_ID_VEHICLE
                                        LEFT JOIN TB_R_SUBASSEMBLY RVEH ON RVEH.PK_ID = VDH.PK_ID_SUBASSEMBLY
                                        LEFT JOIN TB_M_KATASHIKI_MASTER KM ON KM.KATASHIKI_CD = REPLACE(
                                                CASE WHEN VDH.PK_ID_VEHICLE IS NULL THEN RVEH.KATASHIKI_CD ELSE RV.MODEL_CD END, '-', '')
                                        LEFT JOIN TB_M_SUFFIX_MASTER SM1 ON (CASE WHEN VDH.PK_ID_VEHICLE IS NULL THEN RVEH.SUFFIX_CD ELSE RV.SUFFIX_CD END) = SM1.VEHICLE_SUFFIX_CODE AND KM.PK_ID = SM1.PK_ID_KATASHIKI
                                        LEFT JOIN TB_M_SUFFIX_MASTER SM2 ON (CASE WHEN VDH.PK_ID_VEHICLE IS NULL THEN RVEH.SUFFIX_CD ELSE RV.SUFFIX_CD END) = SM2.VEHICLE_SUFFIX_CODE
                                           AND (CASE WHEN VDH.PK_ID_VEHICLE IS NULL THEN RVEH.KATASHIKI_CD ELSE RV.MODEL_CD END IS NULL 
                                                OR LTRIM(RTRIM(CASE WHEN VDH.PK_ID_VEHICLE IS NULL THEN RVEH.KATASHIKI_CD ELSE RV.MODEL_CD END)) = '')
                                        ";
                query.Append($@"
                                WITH DefectDecision AS (
                                    SELECT
                                        VDD.PK_ID_VEH_DEFECT,
                                        VDD.REINSPECTION_DECISION,
                                        VDD.INLINE_REPAIR_COMMENT,
                                        VDD.REPAIRED_BY,
                                        VDD.CREATED_DATE,
                                        VDD.PK_ID_RESP_SHOP,
                                        VDD.REPAIRED_AUTH_BY,
                                        ROW_NUMBER() OVER(PARTITION BY VDD.PK_ID_VEH_DEFECT ORDER BY VDD.PK_ID DESC) AS rn
                                    FROM TB_R_VEH_DEFECT_D VDD
                                    JOIN TB_R_VEH_DEFECT_H VDH ON VDD.PK_ID_VEH_DEFECT = VDH.PK_ID
                                    WHERE ({defectDecisionWhere}) {wherecondition1}
                                )
                                SELECT
                                    VDH.PK_ID,
                                    ISNULL(CAST(VDH.PK_ID_VEHICLE as varchar), '') AS PK_ID_VEHICLE,
                                    MM.MODEL_NAME,
                                    BM.BRAND_NAME,
                                    {vinSelect}
                                    ISNULL(RV.BODY_NO,RVEH.BODY_NO) AS BODY_NO,
                                    ISNULL(RV.ASSEMBLY_SEQ_NO, 0) AS ASSEMBLY_SEQ_NO,
                                    ISNULL(RV.SUFFIX_CD,RVEH.SUFFIX_CD) AS SUFFIX_CD,
                                    ISNULL(RV.COLOR_CD,RVEH.COLOR_CD) AS COLOR_CD,
                                    DM.DIVISION_NAME,
                                    ISNULL(RV.IS_VEHICLE_IN_QI,0) AS IS_VEHICLE_IN_QI,
                                    LM.LINE_NAME,
                                    PM.PROCESS_NAME,
                                    VDH.DECLARATION_TYPE,
                                    CASE 
                                        WHEN VDH.DECLARATION_TYPE IN (1, 2) THEN ISNULL(VDH.INSPECTION_CHECK_ITEM,'')
                                        WHEN VDH.DECLARATION_TYPE IN (3, 4) THEN ISNULL(VDH.DEFECT_DESCRIPTION,'')
                                        WHEN VDH.DECLARATION_TYPE = 9 THEN ISNULL(SPM.SUB_ASSEMBLY_PART_NAME,'')
                                        ELSE ''
                                    END AS INSPECTION_CHECK_ITEM,
                                    ISNULL(VDH.ABNORMILITY_CONDITION, '') AS ABNORMILITY_CONDITION,
                                    DRM.DEFECT_RANK_NAME,
                                    ISNULL(DRP.DEFECT_RESP_SHOP_NAME, '') AS DEFECT_RESP_SHOP_NAME,
                                    ISNULL(DefectDecision.REINSPECTION_DECISION, '') AS REINSPECTION_DECISION,
                                    ISNULL(DefectDecision.REPAIRED_BY, '') AS CREATED_BY,
                                    CASE WHEN ISNULL(DefectDecision.REPAIRED_AUTH_BY, '')=''THEN '' ELSE DefectDecision.CREATED_DATE END AS CREATED_DATE,
                                    ISNULL(DefectDecision.INLINE_REPAIR_COMMENT, '') AS INLINE_REPAIR_COMMENT,
                                    CASE WHEN VDH.DEFECT_PHOTO_PATH IS NULL OR VDH.DEFECT_PHOTO_PATH = '' THEN 0 ELSE 1 END AS IS_DEFECT_PHOTO,
                                    VDH.DEFECT_NO,
                                    ISNULL(DefectDecision.REPAIRED_AUTH_BY, '') AS REPAIRED_AUTH_BY
                                FROM TB_R_VEH_DEFECT_H VDH
                                JOIN TB_M_PROCESS_MASTER PM ON PM.PK_ID = VDH.PK_ID_PROCESS
                                JOIN TB_M_LINE_MASTER LM ON LM.PK_ID = PM.PK_ID_LINE
                                JOIN TB_M_DIVISION_MASTER DM ON DM.PK_ID = VDH.PK_ID_DIVISION
                                JOIN TB_M_DEFECT_RANK_MASTER DRM ON DRM.PK_ID = VDH.PK_ID_DEFECT_RANK
                                JOIN TB_M_DEFECT_RESP_MASTER DRP ON DRP.PK_ID = VDH.PK_ID_DEFECT_RESP_SHOP
                                LEFT JOIN TB_M_SUB_ASSEMBLY_PART_MASTER SPM ON SPM.PK_ID = VDH.PK_ID_SUB_ASSY_PART
                                JOIN DefectDecision ON DefectDecision.PK_ID_VEH_DEFECT = VDH.PK_ID
                                {joinPart}
                                JOIN TB_M_MODEL_MASTER MM ON MM.PK_ID = ISNULL(SM1.PK_ID_MODEL,SM2.PK_ID_MODEL)
                                JOIN TB_M_BRAND_NAME BM ON BM.PK_ID = ISNULL(SM1.PK_ID_BRAND_NAME,SM2.PK_ID_BRAND_NAME)
                                WHERE VDH.DEFECT_NO IS NOT NULL
                                  AND DefectDecision.rn =  1 {whereCondition} {wherecondition2} 
                                ORDER BY VDH.CREATED_DATE DESC
                            ");
                string finalquery = query.ToString();
                rc = dbc.SelectQuery(ref errorMessage, finalquery, ref tmpInlineRepair);
                if (rc < 0)
                {
                    log.Error("Error:" + errorMessage);
                    op.returnMessage = errorMessage;
                    op.returnValue = rc;
                    return rc;
                }
                int rowCount = tmpInlineRepair.Rows.Count;
                if (rowCount == 0)
                {
                    op.returnMessage = "No Data Found";
                    op.returnValue = -2;
                    return rc;
                }
                else
                {
                    var vehicleDefectArray = new VehicleDefectData[rowCount];
                    Parallel.ForEach(tmpInlineRepair.AsEnumerable(), (row, state, index) =>
                    {
                        var vehicleDefect = new VehicleDefectData
                        {
                            PK_ID = Convert.ToInt32(row["PK_ID"]),
                            PK_ID_VEHICLE = row["PK_ID_VEHICLE"].ToString(),
                            VIN = row["VIN"].ToString(),
                            SubAssyNo = row["SUB_ASSEMBLY_PART_NUMBER"].ToString(),
                            ModelName = row["MODEL_NAME"].ToString(),
                            BrandName = row["BRAND_NAME"].ToString(),
                            BodyNo = row["BODY_NO"].ToString(),
                            Assemblyseqno = row["ASSEMBLY_SEQ_NO"].ToString(),
                            SuffixCd = row["SUFFIX_CD"].ToString(),
                            ColorCd = row["COLOR_CD"].ToString(),
                            division = row["DIVISION_NAME"].ToString(),
                            IsVehicleInQI = Convert.ToBoolean(row["IS_VEHICLE_IN_QI"]),
                            LineName = row["LINE_NAME"].ToString(),
                            ProcessName = row["PROCESS_NAME"].ToString(),
                            Declartiontype = row["DECLARATION_TYPE"].ToString(),
                            checkItem = row["INSPECTION_CHECK_ITEM"].ToString(),
                            abcondition = row["ABNORMILITY_CONDITION"].ToString(),
                            DefectRank = row["DEFECT_RANK_NAME"].ToString(),
                            Defectshop = row["DEFECT_RESP_SHOP_NAME"].ToString(),
                            ReinspectionDecision = row["REINSPECTION_DECISION"].ToString(),
                            Repairby = row["CREATED_BY"].ToString(),
                            RepairDate = row["CREATED_DATE"].ToString(),
                            InlineRepairComment = row["INLINE_REPAIR_COMMENT"].ToString(),
                            IS_DEFECT_PHOTO = row["IS_DEFECT_PHOTO"].ToString(),
                            DEFECT_NO = row["DEFECT_NO"].ToString(),
                            REPAIRED_AUTH_BY = row["REPAIRED_AUTH_BY"].ToString()
                        };

                        vehicleDefectArray[index] = vehicleDefect;
                    });

                    op.InlineRepairDefectData = vehicleDefectArray.ToList();

                }
            }
            return rc;
        }
    }
}