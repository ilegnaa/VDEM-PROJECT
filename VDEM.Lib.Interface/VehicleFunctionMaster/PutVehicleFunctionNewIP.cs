using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleFunctionMaster
{
    [DataContract]
    public class PutVehicleFunctionNewIP : InputDto
    {
        [DataMember]
        public TB_M_VEH_FUNCTION_MASTER vehicleFunctionMaster { get; set; }

        public PutVehicleFunctionNewIP()
        {
            vehicleFunctionMaster = new TB_M_VEH_FUNCTION_MASTER();
        }
    }
}
