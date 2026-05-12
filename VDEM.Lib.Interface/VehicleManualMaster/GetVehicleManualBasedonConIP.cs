using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class GetVehicleManualBasedonConIP : InputDto
    {
        [DataMember]
        public string plantPkid { get; set; }

        [DataMember]
        public string modelPkid { get; set; }

        [DataMember]
        public string katashikiPkid { get; set; }

        [DataMember]
        public string suffixPkid { get; set; }

        public GetVehicleManualBasedonConIP()
        {
            plantPkid = string.Empty;
            modelPkid = string.Empty;
            katashikiPkid = string.Empty;
            suffixPkid = string.Empty;
        }
    }
}
