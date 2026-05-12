using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkathenConditionMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.HenkathenConditionMaster
{
    public class GetHenkathenConditionMasterBL : BusinessLogicBC
    {
        public GetHenkathenConditionMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Henkathen Condition master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Henkathen Condition master data</returns>
        public int GetHenkathenConditionMaster(ref GetHenkathenConditionMasterIP ip, ref GetHenkathenConditionMasterOP op)
        {
            List<TB_M_PLANT_MASTER> tmpPlant = new List<TB_M_PLANT_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PLANT_NAME ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpPlant);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.plantMaster = tmpPlant;

            List<TB_M_HENKATHEN_CATEGORY> tmpCategory = new List<TB_M_HENKATHEN_CATEGORY>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by PK_ID ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpCategory);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.henkathenCategoryMaster = tmpCategory;

            List<TB_M_HENKATHEN_CONDITION> tmpHenkathenCondition = new List<TB_M_HENKATHEN_CONDITION>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by HENKATHEN_CONDITION_NAME";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHenkathenCondition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.henkathenConditionMaster = tmpHenkathenCondition;

            return rc;
        }
    }
}
