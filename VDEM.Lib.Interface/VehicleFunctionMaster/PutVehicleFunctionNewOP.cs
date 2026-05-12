using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleFunctionMaster
{
    [DataContract]
    public class PutVehicleFunctionNewOP : OutputDto
    {
        [DataMember]
        public TB_M_VEH_FUNCTION_MASTER vehicleFunctionMaster { get; set; }

        public PutVehicleFunctionNewOP()
        {
            vehicleFunctionMaster = new TB_M_VEH_FUNCTION_MASTER();
        }
    }
}
