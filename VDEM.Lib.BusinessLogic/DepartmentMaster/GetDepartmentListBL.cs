using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DepartmentMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DepartmentMaster
{
    public class GetDepartmentListBL : BusinessLogicBC
    {
        public GetDepartmentListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch user department data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing department master data</returns>
        public int GetDepartmentList(ref GetDepartmentListIP ip, ref GetDepartmentListOP op)
        {
            
            List<TB_M_USER_DEPT_MASTER> tmpDepartment = new List<TB_M_USER_DEPT_MASTER>();

            if (ip.activeStatus == "Deactivated")
            {
                ip.activeStatus = "0";
            }
            if (ip.activeStatus == "Active")
            {
                ip.activeStatus = "1";
            }
            
            whereCondition = "where PK_ID > 0";
            if (ip.department != "ALL")
            {
                whereCondition += " and USER_DEPARTMENT_NAME = '" + ip.department + "'";
            }
            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }
            if (ip.division != "ALL")
            {
                whereCondition += " and PK_ID_DIVISION = " + ip.division;
            }
            if (ip.activeStatus != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.activeStatus;
            }

            whereCondition += " order by USER_DEPARTMENT_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDepartment);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.departmentMaster = tmpDepartment;

            return rc;
        }
    }
}
