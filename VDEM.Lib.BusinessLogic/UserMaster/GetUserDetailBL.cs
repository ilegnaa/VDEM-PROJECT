using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.UserMaster;

namespace VDEM.Lib.BusinessLogic.UserMaster
{
    public class GetUserDetailBL : BusinessLogicBC
    {
        public GetUserDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific user.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing user data</returns>
        public int GetUserDetail(ref GetUserDetailIP ip, ref GetUserDetailOP op)
        {
            
            TB_M_USER_MASTER tmpUser = new TB_M_USER_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpUser);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.userMaster = tmpUser;
            return rc;
        }
    }
}
