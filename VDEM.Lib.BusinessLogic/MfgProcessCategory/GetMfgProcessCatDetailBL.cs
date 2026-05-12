using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.MfgProcessCategory;

namespace VDEM.Lib.BusinessLogic.MfgProcessCategory
{
    public class GetMfgProcessCatDetailBL : BusinessLogicBC
    {
        public GetMfgProcessCatDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Inspection.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Inspection location data</returns>
        public int GetMfgProcessCatDetail(ref GetMfgProcessCatDetailIP ip, ref GetMfgProcessCatDetailOP op)
        {
            
            TB_M_MFG_PROCESS_CAT_MASTER tmpMfgProcessMaster = new TB_M_MFG_PROCESS_CAT_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpMfgProcessMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.mfgProcessCatMaster = tmpMfgProcessMaster;
            return rc;
        }
    }
}
