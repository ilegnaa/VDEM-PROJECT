using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecConditionMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SpecConditionMaster
{
    public class GetSpecConditionMasterBL : BusinessLogicBC
    {
        public GetSpecConditionMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch SpecCondition master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing SpecCondition master data</returns>
        public int GetSpecConditionMaster(ref GetSpecConditionMasterIP ip, ref GetSpecConditionMasterOP op)
        {
            
            List<TB_M_SPEC_CONDITION> tmpSpecCondition = new List<TB_M_SPEC_CONDITION>();
            whereCondition = " Where PK_ID > 0  order by PK_ID desc";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specConditionMaster = tmpSpecCondition;

            return rc;
        }
    }
}
