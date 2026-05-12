using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.ZoneMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.ZoneMaster
{
    public class GetZoneMasterBL : BusinessLogicBC
    {
        public GetZoneMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch zone master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing zone master data</returns>
        public int GetZoneMaster(ref GetZoneMasterIP ip, ref GetZoneMasterOP op)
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


            List<TB_M_ZONE_MASTER> tmpZone = new List<TB_M_ZONE_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by ZONE_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpZone);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.zoneMaster = tmpZone;

            return rc;
        }
    }
}
