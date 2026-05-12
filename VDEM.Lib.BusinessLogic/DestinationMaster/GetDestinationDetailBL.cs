using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DestinationMaster;

namespace VDEM.Lib.BusinessLogic.DestinationMaster
{
    public class GetDestinationDetailBL : BusinessLogicBC
    {
        public GetDestinationDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Destination Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Destination Type data</returns>
        public int GetDestinationDetail(ref GetDestinationDetailIP ip, ref GetDestinationDetailOP op)
        {
            
            TB_M_DESTINATION tmpDestination = new TB_M_DESTINATION();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpDestination);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.DestinationMaster = tmpDestination;
            return rc;
        }
    }
}
