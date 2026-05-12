using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleFunctionMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.VehicleFunctionMaster
{
    public class GetVehicleFunctionMasterBL : BusinessLogicBC
    {
        public GetVehicleFunctionMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Vehicle Function master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle Function master data</returns>
        public int GetVehicleFunctionMaster(ref GetVehicleFunctionMasterIP ip, ref GetVehicleFunctionMasterOP op)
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

         

            List<TB_M_VEH_FUNCTION_MASTER> tmpVehicleFunction = new List<TB_M_VEH_FUNCTION_MASTER>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by VEHICLE_FUNCTION_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleFunction);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.vehicleFunctionMaster = tmpVehicleFunction;

            return rc;
        }
    }
}
