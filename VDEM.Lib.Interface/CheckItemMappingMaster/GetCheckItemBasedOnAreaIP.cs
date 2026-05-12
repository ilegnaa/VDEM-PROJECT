using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemBasedOnAreaIP : InputDto
    {
        [DataMember]
        public string areaPkId { get; set; }

        [DataMember]
        public string modelcd { get; set; }

        public GetCheckItemBasedOnAreaIP()
        {
            areaPkId = string.Empty;
            modelcd = string.Empty;
        }
    }
}
