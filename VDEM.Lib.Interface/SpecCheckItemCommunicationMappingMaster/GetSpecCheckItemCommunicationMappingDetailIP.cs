using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemCommunicationMappingDetailIP : InputDto
    {
        [DataMember]
        public string pkSpecItemId { get; set; }

        public GetSpecCheckItemCommunicationMappingDetailIP()
        {
            pkSpecItemId = string.Empty;
        }
    }
}
