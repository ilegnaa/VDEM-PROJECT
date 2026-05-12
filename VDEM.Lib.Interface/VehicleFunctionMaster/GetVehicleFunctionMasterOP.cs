using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleFunctionMaster
{
    [DataContract]
    public class GetVehicleFunctionMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_VEH_FUNCTION_MASTER> vehicleFunctionMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetVehicleFunctionMasterOP()
        {
            vehicleFunctionMaster = new List<TB_M_VEH_FUNCTION_MASTER>();

            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
