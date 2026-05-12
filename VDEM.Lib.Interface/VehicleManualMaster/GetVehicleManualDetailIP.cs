using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class GetVehicleManualDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetVehicleManualDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
