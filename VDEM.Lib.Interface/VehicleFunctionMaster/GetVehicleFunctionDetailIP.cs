using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleFunctionMaster
{
    [DataContract]
    public class GetVehicleFunctionDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetVehicleFunctionDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
