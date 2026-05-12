using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SpecElementMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SpecElementMaster
{
    public class GetSpecElementListBL : BusinessLogicBC
    {
        public GetSpecElementListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch spec element master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing spec element master data</returns>
        public int GetSpecElementList(ref GetSpecElementListIP ip, ref GetSpecElementListOP op)
        {
            
            List<TB_M_SPEC_ELEMENT_MASTER> tmpSpecElement = new List<TB_M_SPEC_ELEMENT_MASTER>();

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

            if (ip.division != "ALL")
            {
                whereCondition += " and PK_ID_DIVISION = " + ip.division;
            }

            if (ip.isActive != "ALL")
            {
                whereCondition += " and IS_ACTIVE = " + ip.isActive;
            }

            whereCondition += " order by SPEC_ELEMENT_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSpecElement);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.specElementMaster = tmpSpecElement;

            return rc;
        }
    }
}
