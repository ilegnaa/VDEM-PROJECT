using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ReasonMaster;

namespace VDEM.Lib.BusinessLogic.ReasonMaster
{
    public class GetReasonDetailBL : BusinessLogicBC
    {
        public GetReasonDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Reason.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Reason data</returns>
        public int GetReasonDetail(ref GetReasonDetailIP ip, ref GetReasonDetailOP op)
        {
            
            TB_M_REASON_MASTER tmpReason = new TB_M_REASON_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpReason);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.reasonMaster = tmpReason;
            return rc;
        }
    }
}
