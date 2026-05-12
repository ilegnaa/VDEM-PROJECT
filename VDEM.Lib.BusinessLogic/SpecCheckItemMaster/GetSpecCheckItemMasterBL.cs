using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemMaster;
using System.Collections.Generic;
using System.Data;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemMaster
{
    public class GetSpecCheckItemMasterBL : BusinessLogicBC
    {
        public GetSpecCheckItemMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data reuired for SpecCheckItem master
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data reuired for SpecCheckItem master</returns>
        public int GetSpecCheckItemMaster(ref GetSpecCheckItemMasterIP ip, ref GetSpecCheckItemMasterOP op)
        {
            
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 order by PLANT_NAME ASC";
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

            List<TB_M_USER_DEPT_MASTER> tmpDepartment = new List<TB_M_USER_DEPT_MASTER>();
            whereCondition = " Where PK_ID > 0 order by USER_DEPARTMENT_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDepartment);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.departmentMaster = tmpDepartment;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpLine);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.lineMaster = tmpLine;

            List<TB_M_MODEL_MASTER> tmpModel = new List<TB_M_MODEL_MASTER>();
            whereCondition = " Where PK_ID > 0 order by MODEL_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpModel);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.modelMaster = tmpModel;

            List<TB_M_SPEC_ELEMENT_MASTER> tmpSpec = new List<TB_M_SPEC_ELEMENT_MASTER>();
            whereCondition = " Where PK_ID > 0 order by SPEC_ELEMENT_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpec);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specElement = tmpSpec;

            List<TB_M_AREA_MAIN> tmpAreaMain = new List<TB_M_AREA_MAIN>();
            whereCondition = " Where PK_ID > 0 order by AREA_MAIN_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaMain);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMainMaster = tmpAreaMain;

            List<TB_M_INSPECTION_METHOD_MASTER> tmpInspMethod = new List<TB_M_INSPECTION_METHOD_MASTER>();
            whereCondition = " Where PK_ID > 0 order by INSPECTION_METHOD_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspMethod);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspMethodMaster = tmpInspMethod;


            List<TB_M_INSPECTION_FREQ_MASTER> tmpInspFrequency = new List<TB_M_INSPECTION_FREQ_MASTER>();
            whereCondition = " Where PK_ID > 0 order by INSPECTION_FREQUENCY_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInspFrequency);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspFrequencyMaster = tmpInspFrequency;

            List<TB_M_DEFECT_RANK_MASTER> tmpDefectRank = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = " Where PK_ID > 0 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectRankMaster = tmpDefectRank;

            List<TB_M_DEFECT_PRIORITY_MASTER> tmpDefectPriority = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            whereCondition = " Where PK_ID > 0 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectPriority);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectPriorityMaster = tmpDefectPriority;

            List<TB_M_DEFECT_RESP_MASTER> tmpDefectResponsibility = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where PK_ID > 0 order by DISPLAY_SEQUENCE ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectResponsibility);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectResponsibilityMaster = tmpDefectResponsibility;

            List<TB_M_DEFECT_CATAGORY_MASTER> tmpDefectCategory = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            whereCondition = " Where PK_ID > 0 order by DEFECT_CATAGORY_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectCategory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectCategoryMaster = tmpDefectCategory;

            List<TB_M_ZONE_MASTER> tmpZone = new List<TB_M_ZONE_MASTER>();
            whereCondition = " Where PK_ID > 0 order by ZONE_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZone);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.zoneMaster = tmpZone;

            List<TB_M_SYSTEM_MASTER> tmpSystem = new List<TB_M_SYSTEM_MASTER>();
            whereCondition = " Where PK_ID > 0 order by VEHICLE_SYSTEM_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSystem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.systemMaster = tmpSystem;

            List<TB_M_VEH_FUNCTION_MASTER> tmpVehicleFunction = new List<TB_M_VEH_FUNCTION_MASTER>();
            whereCondition = " Where PK_ID > 0 order by VEHICLE_FUNCTION_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleFunction);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.vehicleFunctionMaster = tmpVehicleFunction;

            List<TB_M_RE_INSPECTION_LOC_MASTER> tmpReinspectionLocation = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            whereCondition = " Where PK_ID > 0 order by RE_INSPECTION_LOC_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpReinspectionLocation);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.reInspectionLocationMaster = tmpReinspectionLocation;

            List<TB_M_MFG_PROCESS_CAT_MASTER> tmpMfg = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
            whereCondition = " Where PK_ID > 0 order by MFG_PROCESS_CATAGORY_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMfg);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.mfgCategoryMaster = tmpMfg;

            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecChkMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where PK_ID > 0 order by PK_ID ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecChkMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specCheckListMaster = tmpSpecChkMaster;


            List<TB_M_GALC_STD_CONDITIONS> tmpGalc = new List<TB_M_GALC_STD_CONDITIONS>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE = 1 order by GALC_FIELD ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGalc);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.galcMaster = tmpGalc;

            List<TB_M_ABNORMAL_GROUP> tmpAbnormalGroup = new List<TB_M_ABNORMAL_GROUP>();
            whereCondition = " Where PK_ID > 0 order by ABNORMAL_GROUP_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormalGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalGroup = tmpAbnormalGroup;

            List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpDefectMap = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            whereCondition = " Where PK_ID > 0  ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectMap = tmpDefectMap;

            List<TB_M_ABNORMAL_CONDITION> tmpAbnormalCondition = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = " Where PK_ID > 0 order by ABNORMAL_CONDITION_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormalCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalCondition = tmpAbnormalCondition;

            List<areaMainElement> areaMainEle = new List<areaMainElement>();

            DataTable tmpAreaMainAreaEle = new DataTable();
            string SqlQueryforArea = @"SELECT AM.AREA_MAIN_NAME,AE.AREA_NAME FROM TB_M_AREA_MASTER AE
                                     left join TB_M_AREA_MAIN AM on AE.PK_ID_AREA_MAIN = AM.PK_ID where 
                                     AE.IS_ACTIVE = 1 order by AREA_MAIN_NAME";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQueryforArea, ref tmpAreaMainAreaEle);
            if (rc < 0)
            {
                
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpAreaMainAreaEle.Rows != null && tmpAreaMainAreaEle.Rows.Count > 0)
            {
                foreach (DataRow row in tmpAreaMainAreaEle.Rows)
                {
                    areaMainElement tmp = new areaMainElement();
                    tmp.areaMain = row["AREA_MAIN_NAME"].ToString();
                    tmp.areaElement = row["AREA_NAME"].ToString();
                    areaMainEle.Add(tmp);
                }
            }

            op.areaMainEleList = areaMainEle;

            return rc;
        }
    }
}
