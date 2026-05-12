using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DestinationMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DestinationMaster
{
    public class GetDestinationListBL : BusinessLogicBC
    {
        public GetDestinationListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Destination master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Destination master data</returns>
        public int GetDestinationList(ref GetDestinationListIP ip, ref GetDestinationListOP op)
        {
            
            List<TB_M_DESTINATION> tmpDestination = new List<TB_M_DESTINATION>();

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

            whereCondition += " order by DESTINATION_NAME ASC";
            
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
