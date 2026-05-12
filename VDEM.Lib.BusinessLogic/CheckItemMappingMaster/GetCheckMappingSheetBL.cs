using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.CheckItemMappingMaster;

namespace VDEM.Lib.BusinessLogic.CheckItemMappingMaster
{
    public class GetCheckMappingSheetBL : BusinessLogicBC
    {
        public GetCheckMappingSheetBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetCheckMappingSheet(ref GetCheckMappingSheetIP ip, ref GetCheckMappingSheetOP op)
        {
            DataTable tmpCheckItemMappings = new DataTable();

            string sqlQuery = "";

            if (ip.IsModified || (ip.isFromSchedule && ip.IsSameSchedule))
            {
                sqlQuery = @"
                        WITH CTE AS (
                        SELECT *,
                        ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                        FROM TB_M_SCHEDULE SCH
                        WHERE PK_ID_MODEL = " + ip.modelPkId + @" AND PK_ID_PROCESS IN (" + ip.processId + @") AND PK_ID = "+ip.PK_ID_SCHEDULE+@" )";
            }
            else
            {
                if (ip.isFromSchedule && !ip.IsSameSchedule)
                {
                    sqlQuery = @"
                        WITH CTE AS (
                        SELECT *,
                        ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                        FROM TB_M_SCHEDULE SCH
                        WHERE SCH.IS_ACTIVE = 1 AND PK_ID_MODEL = " + ip.modelPkId + @" AND PK_ID_PROCESS IN (" + ip.processId + @") 
                        )";
                    if (ip.processId == "ALL")
                    {
                        sqlQuery = @"
                        WITH CTE AS (
                        SELECT *,
                        ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                        FROM TB_M_SCHEDULE SCH
                        WHERE SCH.IS_ACTIVE = 1 AND PK_ID_MODEL = " + ip.modelPkId + @" AND PK_ID_PROCESS IN (" + ip.processId + @") AND ((PK_ID_PROCESS="+ ip.ScheduleProcess + @") OR (PK_ID_PROCESS <> "+ ip.ScheduleProcess + @" AND MOBILE_SYNCH_DATETIME IS NOT NULL))
                        )";
                    }          
                }
                else
                {
                    sqlQuery = @"
                        WITH CTE AS (
                        SELECT *,
                        ROW_NUMBER() OVER ( PARTITION BY PK_ID_MODEL,PK_ID_PROCESS ORDER BY PK_ID_MODEL,PK_ID DESC) AS ROW_NUM
                        FROM TB_M_SCHEDULE SCH
                        WHERE SCH.IS_ACTIVE = 1 AND (SCHEDULE_IMPLIMENT_TIME IS NOT NULL AND (PK_ID_VEHICLE IS NOT NULL OR PK_ID_SUBASSY IS NOT NULL)) AND PK_ID_MODEL = " + ip.modelPkId + @" AND PK_ID_PROCESS IN (" + ip.processId + @")
                        )";
                }
            }

            sqlQuery += @"
                                select INC.PK_ID, PM.PLANT_NAME,DIM.DIVISION_NAME, DM.USER_DEPARTMENT_NAME, LM.LINE_NAME, INC.CVIS_NO, MM.MODEL_NAME, AM.AREA_MAIN_NAME,
                                AE.AREA_NAME,INC.VEHICLE_INSPECTION_CHECK_ITEM,INF.INSPECTION_FREQUENCY_NAME,
                                DP.DEFECT_PRIORITY_NAME,RLM.RE_INSPECTION_LOC_NAME, ZM.ZONE_NAME, SM.VEHICLE_SYSTEM_NAME, FM.VEHICLE_FUNCTION_NAME,
                                INC.MANUFACTURING_LINE,INC.MANUFACTURING_PROCESS, MPC.MFG_PROCESS_CATAGORY_NAME,
                                INC.TEBA,INC.PHOTO_PATH, INC.JKK, INC.WISNO, INC.IS_ACTIVE,AG.ABNORMAL_GROUP_NAME, AC.ABNORMAL_CONDITION_NAME,
                                CGAC.MIN_TOLERANCE_VALUE, CGAC.MAX_TOLERANCE_VALUE, UOM.UOM_NAME, DR.DEFECT_RANK_NAME, DRS.DEFECT_RESP_SHOP_NAME,
                                IMM.INSPECTION_METHOD_NAME, DFC.DEFECT_CATAGORY_NAME, CGAC.DISPLAY_SEQUENCE,
                                SF.VEHICLE_SUFFIX_CODE,MC.VEHICLE_COLOR_CODE,PR.PROCESS_NAME,KM.KATASHIKI_CD,MNM.VEHICLE_MANUAL_CODE
                                from TB_M_CHECK_ITEM_SFX_PR_MAP SPM
                                left join TB_M_INSP_CHECKITEM INC on INC.PK_ID = SPM.PK_ID_INSP_CHECK_ITEM
                                left join TB_M_SUFFIX_MASTER SF ON SF.PK_ID = SPM.PK_ID_SUFFIX
                                left join TB_M_MODEL_COLOR MC ON MC.PK_ID = SPM.PK_ID_COLOR
								left join TB_M_MANUAL_SFX_MAP MNM ON MNM.PK_ID = SPM.PK_ID_MANUAL
                                left join TB_M_PROCESS_MASTER PR on PR.PK_ID = SPM.PK_ID_PROCESS
                                left join TB_M_KATASHIKI_MASTER KM ON KM.PK_ID = SPM.PK_ID_KATASHIKI
                                left join TB_M_PLANT_MASTER PM on INC.PK_ID_PLANT = PM.PK_ID
                                left join TB_M_DIVISION_MASTER DIM on SPM.PK_ID_DIVISION = DIM.PK_ID
                                left join TB_M_USER_DEPT_MASTER DM on INC.PK_ID_DEPARTMENT = DM.PK_ID
                                left join TB_M_LINE_MASTER LM on INC.PK_ID_INSPECTION_LINE = LM.PK_ID
                                left join TB_M_MODEL_MASTER MM on INC.PK_ID_MODEL_CODE = MM.PK_ID
                                left join TB_M_AREA_MAIN AM on INC.PK_ID_AREA_MAIN = AM.PK_ID
                                left join TB_M_AREA_MASTER AE on INC.PK_ID_VEHICLE_AREA = AE.PK_ID
                                left join TB_M_DEFECT_PRIORITY_MASTER DP on INC.PK_ID_DEFECT_PRIORITY = DP.PK_ID
                                left join TB_M_ZONE_MASTER ZM on INC.PK_ID_VEHICLE_ZONE = ZM.PK_ID
                                left join TB_M_SYSTEM_MASTER SM on INC.PK_ID_VEHICLE_SYSTEM = SM.PK_ID
                                left join TB_M_VEH_FUNCTION_MASTER FM on INC.PK_ID_VEHICLE_FUNCTION = FM.PK_ID
                                left join TB_M_RE_INSPECTION_LOC_MASTER RLM on INC.PK_ID_RE_INSPECTION_LOCATION = RLM.PK_ID
                                left join TB_M_MFG_PROCESS_CAT_MASTER MPC on INC.PK_ID_MANUFACTURING_PROCESS_CATEGORY = MPC.PK_ID
                                left join TB_M_INSPECTION_FREQ_MASTER INF on INC.PK_ID_INSPECTION_FREQUENCY = INF.PK_ID
                                left join TB_M_CHKITEM_GR_ABNORML_CON_MAP CGAC on INC.PK_ID = CGAC.PK_ID_INSP_CHEKITEM and CGAC.IS_ACTIVE <> 0
                                left join TB_M_ABNORMAL_GROUP AG on CGAC.PK_ID_ABNORMAL_GROUP = AG.PK_ID
                                left join TB_M_ABNORMAL_CONDITION AC on CGAC.PK_ID_ABNORMAL_CONDITION = AC.PK_ID
                                left join TB_M_UOM_MASTER UOM on CGAC.PK_ID_UOM= UOM.PK_ID
                                left join TB_M_DEFECT_RANK_MASTER DR on CGAC.PK_ID_DEFECT_RANK= DR.PK_ID
                                left join TB_M_DEFECT_RESP_MASTER DRS on CGAC.PK_ID_DEFECT_RESPONSIBILITY= DRS.PK_ID
                                left join TB_M_INSPECTION_METHOD_MASTER IMM on CGAC.PK_ID_INSPECTION_METHOD= IMM.PK_ID
                                left join TB_M_DEFECT_CATAGORY_MASTER DFC on CGAC.PK_ID_DEFECT_CATEGORY= DFC.PK_ID
                                join CTE SCH ON SCH.PK_ID_MODEL =SPM.PK_ID_MODEL  AND SCH.PK_ID_PROCESS = SPM.PK_ID_PROCESS  ";

            sqlQuery += "where SCH.ROW_NUM=1  ";
            if (ip.suffix != "ALL")
            {
                sqlQuery += " and SF.VEHICLE_SUFFIX_CODE = '" + ip.suffix + "'";
            }
            if (ip.color != "ALL")
            {
                sqlQuery += " and MC.VEHICLE_COLOR_CODE = '" + ip.color + "'";
            }
            if (ip.manual != "ALL")
            {
                sqlQuery += " and MNM.VEHICLE_MANUAL_CODE = '" + ip.manual + "'";
            }

            //if (ip.lineId != "ALL")
            //{
            //    sqlQuery += " and INC.PK_ID_INSPECTION_LINE = " + ip.lineId;
            //}
            if (ip.processId != "ALL")
            {
                sqlQuery += " and PR.PK_ID = " + ip.processId;
            }
            if (ip.areaMainId != "ALL")
            {
                sqlQuery += " and INC.PK_ID_AREA_MAIN = " + ip.areaMainId;
            }
            if (ip.katashikiCode != "ALL")
            {
                sqlQuery += " and KM.KATASHIKI_CD = '" + ip.katashikiCode + "'";
            }
            if (ip.areaElementId != "ALL")
            {
                sqlQuery += " and INC.PK_ID_VEHICLE_AREA = " + ip.areaElementId;
            }
            if (!ip.isFromSchedule)
            {
                sqlQuery += " AND SPM.START_SCHEDULE_PK_ID<=SCH.PK_ID AND (SPM.END_SCHEDULE_PK_ID is null OR SPM.END_SCHEDULE_PK_ID > SCH.PK_ID)";
            }
            else
            {
                if (ip.ModifiedBy != "ALL")
                {
                    whereCondition += " AND (SPM.CREATED_BY='" + ip.ModifiedBy + "' OR SPM.UPDATE_BY='" + ip.ModifiedBy + "')";
                }
                if (ip.ModifyDes == "Delete")
                {
                    whereCondition +=  " AND SPM.END_SCHEDULE_PK_ID=SCH.PK_ID";
                }
                else if (ip.ModifyDes != "ALL")
                {
                    whereCondition += " AND (SPM.END_SCHEDULE_PK_ID IS NULL OR SPM.END_SCHEDULE_PK_ID<>SCH.PK_ID)  AND SPM.MODIFIED_DESCRIPTION LIKE '%" + ip.ModifyDes + "%'";
                }

                if (ip.ACTIVE_STATUS != "ALL")
                {
                    if (ip.ACTIVE_STATUS == "1")
                    {
                        whereCondition += " AND SPM.START_SCHEDULE_PK_ID <= SCH.PK_ID AND (SPM.END_SCHEDULE_PK_ID is null OR SPM.END_SCHEDULE_PK_ID > SCH.PK_ID)";
                    }
                    else if (ip.ACTIVE_STATUS == "0" && ip.ModifyDes == "ALL")
                    {
                        whereCondition += " AND SPM.IS_ACTIVE=0 AND SPM.END_SCHEDULE_PK_ID=SCH.PK_ID";
                    }
                    else if (ip.ACTIVE_STATUS == "0" && ip.ModifyDes != "ALL" && ip.ModifyDes != "Delete")
                    {
                        return rc;
                    }
                }
                else if (ip.ACTIVE_STATUS == "ALL" && !ip.IsModified && ip.ModifyDes != "Delete")
                {
                    whereCondition += !ip.IsSameSchedule ? " AND SPM.START_SCHEDULE_PK_ID <=SCH.PK_ID AND (SPM.END_SCHEDULE_PK_ID is null OR SPM.END_SCHEDULE_PK_ID >SCH.PK_ID)" : " AND SPM.START_SCHEDULE_PK_ID <=SCH.PK_ID AND (SPM.END_SCHEDULE_PK_ID is null OR SPM.END_SCHEDULE_PK_ID >=SCH.PK_ID)";
                }
                if (ip.IsModified && ip.ModifyDes != "Delete")
                {
                    whereCondition += " AND (SPM.START_SCHEDULE_PK_ID =SCH.PK_ID  OR  SPM.END_SCHEDULE_PK_ID=SCH.PK_ID )";
                }
            }

            log.Info("Query:" + sqlQuery);

            rc = dbc.ExecuteSql(ref errorMessage, sqlQuery, ref tmpCheckItemMappings);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<CheckItem> checkItemList = new List<CheckItem>();

            if (tmpCheckItemMappings.Rows != null && tmpCheckItemMappings.Rows.Count > 0)
            {
                foreach (DataRow row in tmpCheckItemMappings.Rows)
                {
                    string photoPath = string.Empty;
                    CheckItem tmp = new CheckItem();
                    tmp.plantName = row["PLANT_NAME"].ToString();
                    tmp.divisionName = row["DIVISION_NAME"].ToString();
                    tmp.departmentName = row["USER_DEPARTMENT_NAME"].ToString();
                    tmp.inspLine = row["LINE_NAME"].ToString();
                    tmp.cvisNo = row["CVIS_NO"].ToString();
                    tmp.modelName = row["MODEL_NAME"].ToString();
                    tmp.vehAreaMain = row["AREA_MAIN_NAME"].ToString();
                    tmp.vehAreaElement = row["AREA_NAME"].ToString();
                    tmp.inspCheckItem = row["VEHICLE_INSPECTION_CHECK_ITEM"].ToString();
                    tmp.inspFrequency = row["INSPECTION_FREQUENCY_NAME"].ToString();
                    tmp.checkItemPriority = row["DEFECT_PRIORITY_NAME"].ToString();
                    tmp.vehZone = row["ZONE_NAME"].ToString();
                    tmp.vehSystem = row["VEHICLE_SYSTEM_NAME"].ToString();
                    tmp.vehFunction = row["VEHICLE_FUNCTION_NAME"].ToString();
                    tmp.reInspLocation = row["RE_INSPECTION_LOC_NAME"].ToString();
                    tmp.mfgLine = row["MANUFACTURING_LINE"].ToString();
                    tmp.mfgProcess = row["MANUFACTURING_PROCESS"].ToString();
                    tmp.mfgCategory = row["MFG_PROCESS_CATAGORY_NAME"].ToString();
                    tmp.TEBA = row["TEBA"].ToString();
                    tmp.jkk = row["JKK"].ToString();
                    tmp.wisNo = row["WISNO"].ToString();
                    tmp.isActive = (bool)row["IS_ACTIVE"];
                    tmp.CheckItemGroup = row["ABNORMAL_GROUP_NAME"].ToString();
                    tmp.AbnormalCondition = row["ABNORMAL_CONDITION_NAME"].ToString();
                    tmp.MinToleranceValue = row["MIN_TOLERANCE_VALUE"].ToString();
                    tmp.MaxToleranceValue = row["MAX_TOLERANCE_VALUE"].ToString();
                    tmp.MeasurementUnits = row["UOM_NAME"].ToString();
                    tmp.DefectRank = row["DEFECT_RANK_NAME"].ToString();
                    tmp.DefectResponsibility = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmp.InspectionMethod = row["INSPECTION_METHOD_NAME"].ToString();
                    tmp.DefectCategory = row["DEFECT_CATAGORY_NAME"].ToString();
                    tmp.DisplaySequence = row["DISPLAY_SEQUENCE"].ToString();
                    tmp.suffixCode = row["VEHICLE_MANUAL_CODE"].ToString() != "#" && row["VEHICLE_MANUAL_CODE"] != null ? row["VEHICLE_SUFFIX_CODE"].ToString() + row["VEHICLE_MANUAL_CODE"].ToString() : row["VEHICLE_SUFFIX_CODE"].ToString();
                    tmp.colorCode = row["VEHICLE_COLOR_CODE"].ToString();
                    tmp.processName = row["PROCESS_NAME"].ToString();
                    tmp.katashikiCode = row["KATASHIKI_CD"].ToString();

                    checkItemList.Add(tmp);
                }
                
            }

            op.checkItemMappings = checkItemList;
            return 0;
        }
    }
}
