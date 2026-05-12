using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkathenConditionMaster;

namespace VDEM.Lib.BusinessLogic.HenkathenConditionMaster
{
    public class GetHenkathenConditionDetailBL : BusinessLogicBC
    {
        public GetHenkathenConditionDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Henkathen Condition Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Henkathen Condition data</returns>
        public int GetHenkathenCOnditionDetail(ref GetHenkathenConditionDetailIP ip, ref GetHenkathenConditionDetailOP op)
        {

            TB_M_HENKATHEN_CONDITION tmpHenkathenCondition = new TB_M_HENKATHEN_CONDITION();
            whereCondition = " Where PK_ID = " + ip.pkId;

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHenkathenCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.henkathenCondition = tmpHenkathenCondition;
            return rc;
        }
    }
}
