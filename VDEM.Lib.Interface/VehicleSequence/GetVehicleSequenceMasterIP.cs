using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleSequence
{
    public class GetVehicleSequenceMasterIP : InputDto
    {

        [DataMember]
        public string plantid { get; set; }
        [DataMember]
        public string divisionid { get; set; }

        [DataMember]
        public string lineid { get; set; }

        public GetVehicleSequenceMasterIP()
        {
            plantid = string.Empty;
            divisionid = string.Empty;
            lineid = string.Empty;
        }
    }
}
