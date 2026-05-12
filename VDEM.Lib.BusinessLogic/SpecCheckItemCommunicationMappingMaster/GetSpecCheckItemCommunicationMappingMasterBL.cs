using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.SpecCheckItemCommunicationMappingMaster
{
    public class GetSpecCheckItemCommunicationMappingMasterBL : BusinessLogicBC
    {
        public GetSpecCheckItemCommunicationMappingMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data for Spec CheckItem Mapping
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for Spec CheckItem Mapping</returns>
        public int GetSpecCheckItemCommunicationMappingMaster(ref GetSpecCheckItemCommunicationMappingMasterIP ip, ref GetSpecCheckItemCommunicationMappingMasterOP op)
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


            List<TB_M_SPEC_CHECKLIST_MASTER> tmpSpecChekItem = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by SPEC_CHECK_ITEM_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecChekItem);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specCheckItemMaster = tmpSpecChekItem;

            List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by SPEC_CONDITION ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            op.specConMaster = tmpSpecCondition;

            List<TB_M_SPEC_ELEMENT_MASTER> tmpSpec = new List<TB_M_SPEC_ELEMENT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by SPEC_ELEMENT_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpec);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specElementMaster = tmpSpec;

            List<TB_M_PROCESS_SPEC_CONDITION_MAP> tmpMap = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 ";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMap);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specConditionCommunicationMapMaster = tmpMap;
            return rc;
        }
    }
}
