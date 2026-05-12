using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleFunctionMaster
{
    [DataContract]
    public class GetVehicleFunctionListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }

        public GetVehicleFunctionListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
