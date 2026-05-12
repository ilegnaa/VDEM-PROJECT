using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.GroupMaster;

namespace VDEM.Lib.BusinessLogic.GroupMaster
{
    public class GetGroupDetailBL : BusinessLogicBC
    {
        public GetGroupDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Group.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Group data</returns>
        public int GetGroupDetail(ref GetGroupDetailIP ip, ref GetGroupDetailOP op)
        {
            TB_M_GROUP_MASTER tmpGroup = new TB_M_GROUP_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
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
