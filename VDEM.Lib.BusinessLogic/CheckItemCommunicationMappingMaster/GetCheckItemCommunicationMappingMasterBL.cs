using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.CheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.CheckItemCommunicationMappingMaster
{
    public class GetCheckItemCommunicationMappingMasterBL : BusinessLogicBC
    {
        public GetCheckItemCommunicationMappingMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data for  CheckItem Mapping
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for  CheckItem Mapping</returns>
        public int GetCheckItemCommunicationMappingMaster(ref GetCheckItemCommunicationMappingMasterIP ip, ref GetCheckItemCommunicationMappingMasterOP op)
        {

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


            List<TB_M_DIVISION_MASTER> tmpDivison = new List<TB_M_DIVISION_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DIVISION_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDivison);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.divisionMaster = tmpDivison;

            List<TB_M_USER_DEPT_MASTER> tmpDept = new List<TB_M_USER_DEPT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by USER_DEPARTMENT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDept);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.deptMaster = tmpDept;

            List<TB_M_LINE_MASTER> tmpLine = new List<TB_M_LINE_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by LINE_NAME ASC";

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
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PROCESS_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.processMaster = tmpProcess;


            List<TB_M_INSP_CHECKITEM> tmpChekItem = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_INSPECTION_CHECK_ITEM ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpChekItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.CheckItemMaster = tmpChekItem;

            List<TB_M_ABNORMAL_GROUP> tmpGroup = new List<TB_M_ABNORMAL_GROUP>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by ABNORMAL_GROUP_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.AbnormalGroupMaster = tmpGroup;

            List<TB_M_ABNORMAL_CONDITION> tmpCondition = new List<TB_M_ABNORMAL_CONDITION>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by ABNORMAL_CONDITION_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.AbnormalConMaster = tmpCondition;


            List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> tmpGrpMap = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGrpMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.AbnormalGroupMapMaster = tmpGrpMap;

            List<TB_M_DEFECT_RESP_MASTER> tmpDefectResp = new List<TB_M_DEFECT_RESP_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DEFECT_RESP_SHOP_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectResp);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectRespMaster = tmpDefectResp;

            List<TB_M_DEFECT_RANK_MASTER> tmpDefectRank = new List<TB_M_DEFECT_RANK_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DEFECT_RANK_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDefectRank);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.defectRankMaster = tmpDefectRank;

            List<TB_M_PROCESS_AB_COND_MAP> tmpMap = new List<TB_M_PROCESS_AB_COND_MAP>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.checkItemCommunicationMapMaster = tmpMap;
            return rc;
        }
    }
}
