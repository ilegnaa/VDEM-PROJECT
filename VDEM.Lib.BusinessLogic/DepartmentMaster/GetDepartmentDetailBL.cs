using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DepartmentMaster;

namespace VDEM.Lib.BusinessLogic.DepartmentMaster
{
    public class GetDepartmentDetailBL : BusinessLogicBC
    {
        public GetDepartmentDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific department.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing department data</returns>
        public int GetDepartmentDetail(ref GetDepartmentDetailIP ip, ref GetDepartmentDetailOP op)
        {
            
            TB_M_USER_DEPT_MASTER tmpdepartment = new TB_M_USER_DEPT_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpdepartment);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.departmentMaster = tmpdepartment;
            return rc;
        }
    }
}
