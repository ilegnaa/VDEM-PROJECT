using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class GetVehicleManualListIP : InputDto
    {
        [DataMember]
        public string plantPKId { get; set; }

        [DataMember]
        public string modelPkId { get; set; }

        [DataMember]
        public string modelName { get; set; }

        [DataMember]
        public string katashikiPkId { get; set; }

        [DataMember]
        public string suffixPkId { get; set; }

        [DataMember]
        public string manualCode { get; set; }

        [DataMember]
        public string isActive { get; set; }

        public GetVehicleManualListIP()
        {
            plantPKId = string.Empty;
            modelPkId = string.Empty;
            modelName = string.Empty;
            katashikiPkId = string.Empty;
            suffixPkId = string.Empty;
            manualCode = string.Empty;
            isActive = string.Empty;
        }
    }
}
