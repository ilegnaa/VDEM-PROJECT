using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ExportInspCheckItemMaster;
using System.Collections.Generic;
using System.Linq;
using System.Data;

namespace VDEM.Lib.BusinessLogic.ExportInspCheckItemMaster
{
    public class GetExportInspCheckItemMasterForAddEditBL : BusinessLogicBC
    {
        public GetExportInspCheckItemMasterForAddEditBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch area master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetExportInspCheckItemMasterForAddEdit(ref GetExportInspCheckItemMasterForAddEditIP ip, ref GetExportInspCheckItemMasterForAddEditOP op)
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

            List<TB_M_AREA_MASTER> tmpArea = new List<TB_M_AREA_MASTER>();
            whereCondition = " Where PK_ID > 0 order by AREA_NAME ASC";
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
            whereCondition = " Where PK_ID > 0 order by AREA_MAIN_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAreaMan);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.areaMainMaster = tmpAreaMan;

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

            List<TB_M_DEFECT_PRIORITY_MASTER> tmpDefectPriority = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            whereCondition = " Where PK_ID > 0 order by DEFECT_PRIORITY_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectPriority);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectPriorityMaster = tmpDefectPriority;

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
            op.abnormalityGroup = tmpAbnormalGroup;

            List<TB_M_ABNORMAL_CONDITION> tmpAbnormalCondition = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = " Where PK_ID > 0 order by ABNORMAL_CONDITION_NAME asc";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormalCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalityCondition = tmpAbnormalCondition;

            List<TB_M_UOM_MASTER> tmpUomMaster = new List<TB_M_UOM_MASTER>();
            whereCondition = " Where PK_ID > 0 order by UOM_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUomMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.uomMaster = tmpUomMaster;

            List<TB_M_DEFECT_RANK_MASTER> tmpRank = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = " Where PK_ID > 0 order by DEFECT_RANK_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectRankMaster = tmpRank;

            List<TB_M_DEFECT_RESP_MASTER> tmpResp = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where PK_ID > 0 order by DEFECT_RESP_SHOP_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectRespMaster = tmpResp;

            List<TB_M_INSPECTION_METHOD_MASTER> tmpInsp = new List<TB_M_INSPECTION_METHOD_MASTER>();
            whereCondition = " Where PK_ID > 0 order by INSPECTION_METHOD_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpInsp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.inspMethodMaster = tmpInsp;

            List<TB_M_INSP_CHECKITEM> tmpChkItm = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = " Where PK_ID > 0 order by VEHICLE_INSPECTION_CHECK_ITEM ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpChkItm);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            tmpChkItm = tmpChkItm.GroupBy(m => new { m.PK_ID_VEHICLE_AREA, m.VEHICLE_INSPECTION_CHECK_ITEM }).Select(group => group.First()).ToList();
            op.inspCheckItemMasterList = tmpChkItm;

            DataTable tmpAbnormalGrpCon = new DataTable();
            string SqlQuery = @"SELECT AC.ABNORMAL_CONDITION_NAME, AG.ABNORMAL_GROUP_NAME FROM TB_M_ABNORMAL_CONDITION AC 
                                left join TB_M_ABNORMAL_GROUP AG on AG.PK_ID = AC.PK_ID_GROUP order by AG.ABNORMAL_GROUP_NAME";
            rc = dbc.ExecuteSql(ref errorMessage, SqlQuery, ref tmpAbnormalGrpCon);
            if (rc < 0)
            {
                
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            List<abnormalGrpCon> GrpConList = new List<abnormalGrpCon>();

            if (tmpAbnormalGrpCon.Rows != null && tmpAbnormalGrpCon.Rows.Count > 0)
            {
                foreach (DataRow row in tmpAbnormalGrpCon.Rows)
                {
                    abnormalGrpCon tmp = new abnormalGrpCon();
                    tmp.abnormalGroup = row["ABNORMAL_GROUP_NAME"].ToString();
                    tmp.abnormalCondition = row["ABNORMAL_CONDITION_NAME"].ToString();
                    GrpConList.Add(tmp);
                }
            }

            op.abnormalGrpConLst = GrpConList;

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

            List<areaMainElement> areaMainEle = new List<areaMainElement>();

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

            op.areaMainElementList = areaMainEle;

            List<TB_M_DIVISION_MASTER> tmpDiv = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 AND IS_ACTIVE=1";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDiv);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.DivisionMaster = tmpDiv;

            return rc;
        }
    }
}
