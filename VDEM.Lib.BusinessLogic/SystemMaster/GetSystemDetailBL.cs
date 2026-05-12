using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SystemMaster;

namespace VDEM.Lib.BusinessLogic.SystemMaster
{
    public class GetSystemDetailBL : BusinessLogicBC
    {
        public GetSystemDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Inspection.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Inspection location data</returns>
        public int GetSystemDetail(ref GetSystemDetailIP ip, ref GetSystemDetailOP op)
        {
            
            TB_M_SYSTEM_MASTER tmpSystemMaster = new TB_M_SYSTEM_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSystemMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.systemMaster = tmpSystemMaster;
            return rc;
        }
    }
}
