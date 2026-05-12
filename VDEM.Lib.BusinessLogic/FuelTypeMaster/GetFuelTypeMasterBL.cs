using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.FuelTypeMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.FuelTypeMaster
{
    public class GetFuelTypeMasterBL : BusinessLogicBC
    {
        public GetFuelTypeMasterBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Fuel Type master data
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Fuel Type master data</returns>
        public int GetFuelTypeMaster(ref GetFuelTypeMasterIP ip, ref GetFuelTypeMasterOP op)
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


            List<TB_M_FUEL_TYPE> tmpFuelType = new List<TB_M_FUEL_TYPE>();
            whereCondition = " Where PK_ID > 0 and IS_ACTIVE = 1 order by FUEL_NAME ASC";
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpFuelType);
            if (rc < 0)
            {
                log.Error("Error: " + errorMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.FuelTypeMaster = tmpFuelType;

            return rc;
        }
    }
}
