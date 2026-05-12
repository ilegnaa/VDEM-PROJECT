using VDEM.Lib.Database;
using VDEM.Lib.BusinessLogic.Helper;
using VDEM.Lib.Interface.VehicleFunctionMaster;

namespace VDEM.Lib.BusinessLogic.VehicleFunctionMaster
{
    public class GetVehicleFunctionDetailBL : BusinessLogicBC
    {
        public GetVehicleFunctionDetailBL(ref DBConnection dbco)
        {
            dbc = dbco;
        }

        /// <summary>
        /// Business logic to fetch detail of specific Vehicle Function.
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="op"></param>
        /// <returns>Object containing Vehicle Function data</returns>
        public int GetVehicleFunctionDetail(ref GetVehicleFunctionDetailIP ip, ref GetVehicleFunctionDetailOP op)
        {
            
            TB_M_VEH_FUNCTION_MASTER tmpVehicleFunction = new TB_M_VEH_FUNCTION_MASTER();
            whereCondition = " Where PK_ID = " + ip.pkId;
            
            rc = dbc.Select(ref errorMessage, whereCondition, ref tmpVehicleFunction);
            if (rc < 0)
            {
                log.Error("Error: " + op.returnMessage);
                op.returnMessage = errorMessage;
                op.returnValue = rc;
                return rc;
            }
            op.vehicleFunctionMaster = tmpVehicleFunction;
            return rc;
        }
    }
}
