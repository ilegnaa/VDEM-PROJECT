using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetCheckItemCommunicationMappingDetailIP : InputDto
    {
        [DataMember]
        public string pkCheckItemId { get; set; }

        public GetCheckItemCommunicationMappingDetailIP()
        {
            pkCheckItemId = string.Empty;
        }
    }
}
