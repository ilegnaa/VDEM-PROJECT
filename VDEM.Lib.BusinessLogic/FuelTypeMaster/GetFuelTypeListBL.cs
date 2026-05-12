using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.FuelTypeMaster;
using System.Collections.Generic;

namespace VDEM.Lib.BusinessLogic.FuelTypeMaster
{
    public class GetFuelTypeListBL : BusinessLogicBC
    {
        public GetFuelTypeListBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch Fuel Type master data based on input
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Fuel Type master data</returns>
        public int GetFuelTypeList(ref GetFuelTypeListIP ip, ref GetFuelTypeListOP op)
        {
            
            List<TB_M_FUEL_TYPE> tmpFuelType = new List<TB_M_FUEL_TYPE>();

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

            whereCondition += " order by FUEL_NAME ASC";

            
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
