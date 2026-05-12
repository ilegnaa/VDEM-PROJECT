using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.DestinationMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.DestinationMaster
{
    public class GetDestinationMasterBL : BusinessLogicBC
    {
        public GetDestinationMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Destination master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Destination master data</returns>
        public int GetDestinationMaster(ref GetDestinationMasterIP ip, ref GetDestinationMasterOP op)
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

            List<TB_M_DESTINATION> tmpDestination = new List<TB_M_DESTINATION>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by DESTINATION_NAME ASC";
            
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
