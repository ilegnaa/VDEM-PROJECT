using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleFunctionMaster
{
    [DataContract]
    public class GetVehicleFunctionListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_VEH_FUNCTION_MASTER> vehicleFunctionMaster { get; set; }

        public GetVehicleFunctionListOP()
        {
            vehicleFunctionMaster = new List<TB_M_VEH_FUNCTION_MASTER>();
        }
    }
}
