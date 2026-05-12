using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemMappingDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public decimal PK_ID_SCHEDULE { get;set; }

        public GetSpecCheckItemMappingDetailIP()
        {
            pkId = string.Empty;
            PK_ID_SCHEDULE = 0;
        }
    }
}
