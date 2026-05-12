using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.FuelTypeMaster;

namespace VDEM.Lib.BusinessLogic.FuelTypeMaster
{
    public class GetFuelTypeDetailBL : BusinessLogicBC
    {
        public GetFuelTypeDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Fuel Type Master.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Fuel Type data</returns>
        public int GetFuelTypeDetail(ref GetFuelTypeDetailIP ip, ref GetFuelTypeDetailOP op)
        {
            
            TB_M_FUEL_TYPE tmpFuelType = new TB_M_FUEL_TYPE();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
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
