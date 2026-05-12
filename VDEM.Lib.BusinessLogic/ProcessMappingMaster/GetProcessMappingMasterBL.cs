using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ProcessMappingMaster;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace VDEM.Lib.BusinessLogic.ProcessMappingMaster
{
    public class GetProcessMappingMasterBL : BusinessLogicBC
    {
        public GetProcessMappingMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch master data for Process Mapping
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing master data for Process Mapping</returns>
        public int GetProcessMappingMaster(ref GetProcessMappingMasterIP ip, ref GetProcessMappingMasterOP op)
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
            op.divisonMaster = tmpDivison;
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

            List<TB_M_GROUP_MASTER> tmpGroup = new List<TB_M_GROUP_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by GROUP_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpGroup);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.groupMaster = tmpGroup;

            return rc;
        }
    }
}
