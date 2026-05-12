using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.HenkathenConditionMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.HenkathenConditionMaster
{
    public class GetHenkathenConditionListBL : BusinessLogicBC
    {
        public GetHenkathenConditionListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Henkathen Condition master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Henkathen Condition master data</returns>
        public int GetHenkathenConditionList(ref GetHenkathenConditionListIP ip, ref GetHenkathenConditionListOP op)
        {

            List<TB_M_HENKATHEN_CONDITION> tmpHenkathenCOndition = new List<TB_M_HENKATHEN_CONDITION>();

            if (ip.isActive == "Deactivated")
            {
                ip.isActive = "0";
            }
            if (ip.isActive == "Active")
            {
                ip.isActive = "1";
            }

            whereCondition = "where PK_ID > 0";

            if (ip.plantName != "ALL")
            {
                whereCondition += " and PK_ID_PLANT = " + ip.plantName;
            }

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            if (ip.henkatenCategory != "ALL")
            {
                whereCondition += " and PK_ID_HENKATHEN_CATEGORY = " + ip.henkatenCategory;
            }

            

            whereCondition += " order by PK_ID_HENKATHEN_CATEGORY ASC";

            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpHenkathenCOndition);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.henkathenConditionMaster = tmpHenkathenCOndition;

            return rc;
        }
    }
}
