using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.SystemMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.SystemMaster
{
    public class GetSystemMasterBL : BusinessLogicBC
    {
        public GetSystemMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Systemation master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Systemation master data</returns>
        public int GetSystemMaster(ref GetSystemMasterIP ip, ref GetSystemMasterOP op)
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

         

            List<TB_M_SYSTEM_MASTER> tmpSystemMaster = new List<TB_M_SYSTEM_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_SYSTEM_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpSystemMaster);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.systemMaster = tmpSystemMaster;

            return rc;
        }
    }
}
