using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.RoleMaster;

namespace VDEM.Lib.BusinessLogic.RoleMaster
{
    public class GetRoleDetailBL : BusinessLogicBC
    {
        public GetRoleDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific role.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing role data</returns>
        public int GetRoleDetail(ref GetRoleDetailIP ip, ref GetRoleDetailOP op)
        {
            
            TB_M_ROLE_MASTER tmpRole = new TB_M_ROLE_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpRole);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.roleMaster = tmpRole;
            return rc;
        }
    }
}
