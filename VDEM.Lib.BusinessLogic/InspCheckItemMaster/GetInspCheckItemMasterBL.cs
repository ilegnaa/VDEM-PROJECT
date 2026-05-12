using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.InspCheckItemMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.InspCheckItemMaster
{
    public class GetInspCheckItemMasterBL : BusinessLogicBC
    {
        public GetInspCheckItemMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch area master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing area master data</returns>
        public int GetInspCheckItemMaster(ref GetInspCheckItemMasterIP ip, ref GetInspCheckItemMasterOP op)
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
            List<TB_M_INSP_CHECKITEM> tmpArea = new List<TB_M_INSP_CHECKITEM>();
            whereCondition = " Where PK_ID > 0 ";
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpArea);
            if (rc < 0)
            {
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.CheckItemMaster = tmpArea;
            return rc;
        }
    }
}
