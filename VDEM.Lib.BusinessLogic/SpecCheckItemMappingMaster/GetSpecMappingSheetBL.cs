using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.SpecCheckItemMappingMaster;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMappingMaster
{
    public class GetSpecMappingSheetBL : BusinessLogicBC
    {
        public GetSpecMappingSheetBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        public int GetSpecMappingSheet(ref GetSpecMappingSheetIP ip, ref GetSpecMappingSheetOP op)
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
                        WHERE PK_ID_MODEL = " + ip.modelPkId + @" AND PK_ID_PROCESS IN (" + ip.processId + @") AND PK_ID = " + ip.PK_ID_SCHEDULE + @" )";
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
                        WHERE SCH.IS_ACTIVE = 1 AND PK_ID_MODEL = " + ip.modelPkId + @" AND PK_ID_PROCESS IN (" + ip.processId + @") AND ((PK_ID_PROCESS=" + ip.ScheduleProcess + @") OR (PK_ID_PROCESS <> " + ip.ScheduleProcess + @" AND MOBILE_SYNCH_DATETIME IS NOT NULL))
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
                                select PM.PLANT_NAME,DIM.DIVISION_NAME,DM.USER_DEPARTMENT_NAME,LM.LINE_NAME,PRM.PROCESS_NAME,MM.MODEL_NAME,KM.KATASHIKI_CD,
                                SM.VEHICLE_SUFFIX_CODE as VEHICLE_SUFFIX_CODE,MC.VEHICLE_COLOR_CODE,MSM.VEHICLE_MANUAL_CODE,SCM.CVIS_NO,AM.AREA_MAIN_NAME,SEM.SPEC_ELEMENT_NAME,SCM.SPEC_CHECK_ITEM_NAME,
                                IMM.INSPECTION_METHOD_NAME,INF.INSPECTION_FREQUENCY_NAME,DRM.DEFECT_RANK_NAME,DPM.DEFECT_PRIORITY_NAME,DRSM.DEFECT_RESP_SHOP_NAME,
                                ZM.ZONE_NAME,SYM.VEHICLE_SYSTEM_NAME,FM.VEHICLE_FUNCTION_NAME,RIM.RE_INSPECTION_LOC_NAME,SCM.MANUFACTURING_LINE,SCM.MANUFACTURING_PROCESS,
                                MPCM.MFG_PROCESS_CATAGORY_NAME,SCM.TEBA,SCM.JKK,SCM.WISNO,SCM.GALC_FLAG,SCM.GALC_STD_FIELD,SCM.PART_SCAN_FLAG,
                                SC.STANDARD_CONDITION,SC.STD_CONDITION_RANGE,SC.SPEC_CONDITION,DC.DEFECT_CATAGORY_NAME,SC.DISPLAY_SEQUENCE,SC.PHOTO_PATH
                                ,SC.AB_CONDITION
                                from TB_M_SPEC_CHECKLIST_MAPPING SCMM
                                left join TB_M_SPEC_CHECKLIST_MASTER SCM on SCM.PK_ID = SCMM.PK_ID_SPEC_CHECK_ITEM
                                left join TB_M_PLANT_MASTER PM on PM.PK_ID = SCM.PK_ID_PLANT
                                left join TB_M_DIVISION_MASTER DIM on DIM.PK_ID = SCMM.PK_ID_DIVISION
                                left join TB_M_USER_DEPT_MASTER DM on DM.PK_ID = SCM.PK_ID_DEPARTMENT
                                left join TB_M_LINE_MASTER LM on LM.PK_ID = SCM.PK_ID_INSPECTION_LINE
                                left join TB_M_PROCESS_MASTER PRM on PRM.PK_ID = SCMM.PK_ID_PROCESS
                                left join TB_M_MODEL_MASTER MM on MM.PK_ID = SCM.PK_ID_MODEL_CODE  
                                left join TB_M_KATASHIKI_MASTER KM on KM.PK_ID = SCMM.PK_ID_KATASHIKI
                                left join TB_M_SUFFIX_MASTER SM on SM.PK_ID = SCMM.PK_ID_SUFFIX
                                left join TB_M_MODEL_COLOR MC on MC.PK_ID = SCMM.PK_ID_COLOR
                                left join TB_M_AREA_MAIN AM on AM.PK_ID = SCM.PK_ID_AREA_MAIN
                                left join TB_M_SPEC_ELEMENT_MASTER SEM on SEM.PK_ID = SCM.PK_ID_SPEC_ELEMENT
                                left join TB_M_INSPECTION_METHOD_MASTER IMM on IMM.PK_ID = SCM.PK_ID_INSPECTION_METHOD
                                left join TB_M_INSPECTION_FREQ_MASTER INF on INF.PK_ID = SCM.PK_ID_INSPECTION_FREQUENCY
                                left join TB_M_DEFECT_RANK_MASTER DRM on DRM.PK_ID = SCM.PK_ID_DEFECT_RANK
                                left join TB_M_DEFECT_PRIORITY_MASTER DPM on DPM.PK_ID = SCM.PK_ID_DEFECT_PRIORITY
                                left join TB_M_DEFECT_RESP_MASTER DRSM on DRSM.PK_ID = SCM.PK_ID_DEFECT_RESPONSIBILITY
                                left join TB_M_ZONE_MASTER ZM on ZM.PK_ID = SCM.PK_ID_VEHICLE_ZONE
                                left join TB_M_SYSTEM_MASTER SYM on SYM.PK_ID = SCM.PK_ID_VEHICLE_SYSTEM
                                left join TB_M_VEH_FUNCTION_MASTER FM on FM.PK_ID = SCM.PK_ID_VEHICLE_FUNCTION
                                left join TB_M_RE_INSPECTION_LOC_MASTER RIM on RIM.PK_ID = SCM.PK_ID_RE_INSPECTION_LOCATION
                                left join TB_M_MFG_PROCESS_CAT_MASTER MPCM on MPCM.PK_ID = SCM.PK_ID_MANUFACTURING_PROCESS_CATEGORY
                                left join TB_M_SPEC_CONDITION SC on SCM.PK_ID = SC.PK_ID_SPEC_CHECKITEM 
                                left join TB_M_DEFECT_CATAGORY_MASTER DC on SC.PK_ID_DEFECT_CATEGORY = DC.PK_ID
                                left join TB_M_MANUAL_SFX_MAP MSM on MSM.PK_ID_SUFFIX = SCMM.PK_ID_SUFFIX
                                join CTE SCH ON SCH.PK_ID_MODEL =SCMM.PK_ID_MODEL  AND SCH.PK_ID_PROCESS = SCMM.PK_ID_PROCESS ";

            sqlQuery += "where SCH.ROW_NUM=1  ";
            if (ip.suffix != "ALL")
            {
                sqlQuery += " and SM.VEHICLE_SUFFIX_CODE = '" + ip.suffix + "'";
            }
            if (ip.color != "ALL")
            {
                sqlQuery += " and MC.VEHICLE_COLOR_CODE = '" + ip.color + "'";
            }
            if (ip.manual != "ALL")
            {
                sqlQuery += " and MSM.VEHICLE_MANUAL_CODE = '" + ip.manual + "'";
            }
            //if (ip.lineId != "ALL")
            //{
            //    sqlQuery += " and SCM.PK_ID_INSPECTION_LINE = " + ip.lineId;
            //}
            if (ip.processId != "ALL")
            {
                sqlQuery += " and SCMM.PK_ID_PROCESS = " + ip.processId;
            }
            if (ip.katashikiCode != "ALL")
            {
                sqlQuery += " and KM.KATASHIKI_CD = '" + ip.katashikiCode + "'";
            }
            if (!ip.isFromSchedule)
            {
                sqlQuery += " AND SCMM.START_SCHEDULE_PK_ID<=SCH.PK_ID AND (SCMM.END_SCHEDULE_PK_ID is null OR SCMM.END_SCHEDULE_PK_ID > SCH.PK_ID)";
            }
            else
            {
                if (ip.ModifiedBy != "ALL")
                {
                    whereCondition += " AND (SCMM.CREATED_BY='" + ip.ModifiedBy + "' OR SCMM.UPDATE_BY='" + ip.ModifiedBy + "')";
                }
                if (ip.ModifyDes == "Delete")
                {
                    whereCondition +=  " AND SCMM.END_SCHEDULE_PK_ID=SCH.PK_ID";
                }
                else if (ip.ModifyDes != "ALL")
                {
                    whereCondition += " AND (SCMM.END_SCHEDULE_PK_ID IS NULL OR SCMM.END_SCHEDULE_PK_ID<>SCH.PK_ID)  AND SCMM.MODIFIED_DESCRIPTION LIKE '%" + ip.ModifyDes + "%'";
                }

                if (ip.ACTIVE_STATUS != "ALL")
                {
                    if (ip.ACTIVE_STATUS == "1")
                    {
                        whereCondition += " AND SCMM.START_SCHEDULE_PK_ID <= SCH.PK_ID AND (SCMM.END_SCHEDULE_PK_ID is null OR SCMM.END_SCHEDULE_PK_ID > SCH.PK_ID)";
                    }
                    else if (ip.ACTIVE_STATUS == "0" && ip.ModifyDes == "ALL")
                    {
                        whereCondition += " AND SCMM.IS_ACTIVE=0 AND SCMM.END_SCHEDULE_PK_ID=SCH.PK_ID";
                    }
                    else if (ip.ACTIVE_STATUS == "0" && ip.ModifyDes != "ALL" && ip.ModifyDes != "Delete")
                    {
                        return rc;
                    }
                }
                else if (ip.ACTIVE_STATUS == "ALL" && !ip.IsModified && ip.ModifyDes != "Delete")
                {
                    whereCondition += !ip.IsSameSchedule ? " AND SCMM.START_SCHEDULE_PK_ID <=SCH.PK_ID AND (SCMM.END_SCHEDULE_PK_ID is null OR SCMM.END_SCHEDULE_PK_ID >SCH.PK_ID)" : " AND SCMM.START_SCHEDULE_PK_ID <=SCH.PK_ID AND (SCMM.END_SCHEDULE_PK_ID is null OR SCMM.END_SCHEDULE_PK_ID >=SCH.PK_ID)";
                }
                if (ip.IsModified && ip.ModifyDes != "Delete")
                {
                    whereCondition += " AND (SCMM.START_SCHEDULE_PK_ID =SCH.PK_ID  OR  SCMM.END_SCHEDULE_PK_ID=SCH.PK_ID )";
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

            List<SpecItem> specItemList = new List<SpecItem>();

            if (tmpCheckItemMappings.Rows != null && tmpCheckItemMappings.Rows.Count > 0)
            {
                foreach (DataRow row in tmpCheckItemMappings.Rows)
                {
                    string photoPath = string.Empty;
                    SpecItem tmp = new SpecItem();
                    tmp.PlantName = row["PLANT_NAME"].ToString();
                    tmp.DivisionName = row["DIVISION_NAME"].ToString();
                    tmp.DepartmentName = row["USER_DEPARTMENT_NAME"].ToString();
                    tmp.InspLine = row["LINE_NAME"].ToString();
                    tmp.InspProcess = row["PROCESS_NAME"].ToString();
                    tmp.ModelName = row["MODEL_NAME"].ToString();
                    tmp.Katashiki = row["KATASHIKI_CD"].ToString();
                    tmp.Suffix = row["VEHICLE_MANUAL_CODE"].ToString() != "#" && row["VEHICLE_MANUAL_CODE"] != null ? row["VEHICLE_SUFFIX_CODE"].ToString() + row["VEHICLE_MANUAL_CODE"].ToString() : row["VEHICLE_SUFFIX_CODE"].ToString();
                    tmp.Color = row["VEHICLE_COLOR_CODE"].ToString();
                    tmp.CvisNo = row["CVIS_NO"].ToString();
                    tmp.VehAreaMain = row["AREA_MAIN_NAME"].ToString();
                    tmp.SpecElement = row["SPEC_ELEMENT_NAME"].ToString();
                    tmp.SpecCheckItem = row["SPEC_CHECK_ITEM_NAME"].ToString();
                    tmp.InspMethod = row["INSPECTION_METHOD_NAME"].ToString();
                    tmp.InspFrequency = row["INSPECTION_FREQUENCY_NAME"].ToString();
                    tmp.DefectRank = row["DEFECT_RANK_NAME"].ToString();
                    tmp.DefectPriority = row["DEFECT_PRIORITY_NAME"].ToString();
                    tmp.DefectResponsibility = row["DEFECT_RESP_SHOP_NAME"].ToString();
                    tmp.VehZone = row["ZONE_NAME"].ToString();
                    tmp.VehSystem = row["VEHICLE_SYSTEM_NAME"].ToString();
                    tmp.VehFunction = row["VEHICLE_FUNCTION_NAME"].ToString();
                    tmp.ReInspLocation = row["RE_INSPECTION_LOC_NAME"].ToString();
                    tmp.MfgLine = row["MANUFACTURING_LINE"].ToString();
                    tmp.MfgProcess = row["MANUFACTURING_PROCESS"].ToString();
                    tmp.MfgCategory = row["MFG_PROCESS_CATAGORY_NAME"].ToString();
                    tmp.TEBA = row["TEBA"].ToString();
                    tmp.Jkk = row["JKK"].ToString();
                    tmp.WisNo = row["WISNO"].ToString();
                    tmp.IsGalcAvailable = row["GALC_FLAG"].ToString() == "True" ? "Yes" : row["GALC_FLAG"].ToString() == "False" ? "NO" : ""; 
                    tmp.GalcScanCondition = row["GALC_STD_FIELD"].ToString();
                    tmp.IsPartScanAvailable = row["PART_SCAN_FLAG"].ToString() == "True" ? "Yes" : row["PART_SCAN_FLAG"].ToString() == "False" ? "No" : "";
                    tmp.Standard_Condition_Part_Scan = row["STANDARD_CONDITION"].ToString();
                    tmp.Selected_Value_Part_Scan = row["STD_CONDITION_RANGE"].ToString();
                    tmp.SpecCondition = row["SPEC_CONDITION"].ToString();
                    tmp.AbnormalCondition = row["AB_CONDITION"].ToString();
                    tmp.DefectCategory = row["DEFECT_CATAGORY_NAME"].ToString();
                    tmp.DisplayOrder = row["DISPLAY_SEQUENCE"].ToString();
                    tmp.PhotoPath = row["PHOTO_PATH"].ToString();

                    specItemList.Add(tmp);
                }
                
            }

            op.specItemMappings = specItemList;
            return 0;
        }
    }
}
