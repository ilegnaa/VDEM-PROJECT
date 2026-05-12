using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using System.Collections.Generic;
using VDEM.Lib.Interface.RabbitChaseFamilyMaster;

namespace VDEM.Lib.BusinessLogic.RabbitChaseFamily
{
    public class GetRabbitChaseFamilyMasterBL : BusinessLogicBC
    {

        public GetRabbitChaseFamilyMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch RabbitChaseFamily Master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing RabbitChaseFamily Master data</returns>
        public int GetRabbitChaseFamilyMaster(ref GetRabbitChaseFamilyMasterIP ip, ref GetRabbitChaseFamilyMasterOP op)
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
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by USER_DEPARTMENT_NAME ASC";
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

            List<TB_M_RABBITCHASE_FAMILY> tmpRabbit = new List<TB_M_RABBITCHASE_FAMILY>();
            whereCondition = " Where PK_ID > 0 order by FAMILY_NAME,PROCESS_ORDER ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpRabbit);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.rabbitChaseFamilyMaster = tmpRabbit;

            return rc;
        }

        public int GetRabbitChaseMaster(ref GetRabbitChaseFamilyMasterIP ip, ref GetRabbitChaseFamilyMasterOP op)
        {
            List<TB_M_PROCESS_MASTER> tmpProcess = new List<TB_M_PROCESS_MASTER>();
            whereCondition = "WHERE PK_ID_PLANT = " + ip.plantid + "AND PK_ID_DIVISION = " + ip.divisionid + "AND PK_ID_DEPT = " + ip.departmentid + "AND PK_ID_LINE = " + ip.lineid + " AND IS_ACTIVE = 1 order by PROCESS_NAME ASC";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpProcess);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }

            if (tmpProcess.Count == 0)
            {
                return rc;
            }

            return rc;
        }
    }
}
