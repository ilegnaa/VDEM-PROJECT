using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.AbnormalityConditionMaster;

namespace VDEM.Lib.BusinessLogic.AbnormalityConditionMaster
{
    public class GetAbnormalityConditionDetailBL : BusinessLogicBC
    {
        public GetAbnormalityConditionDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Abnormal condition.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Abnormal condition data</returns>
        public int GetAbnormalityConditionDetail(ref GetAbnormalityConditionDetailIP ip, ref GetAbnormalityConditionDetailOP op)
        {
            
            TB_M_ABNORMAL_CONDITION tmpAbnormalCondition = new TB_M_ABNORMAL_CONDITION();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpAbnormalCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.abnormalityConditionMaster = tmpAbnormalCondition;
            return rc;
        }
    }
}
