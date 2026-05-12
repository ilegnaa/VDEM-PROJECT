using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemMappingDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string modelcod { get; set; }

        [DataMember]
        public decimal? PK_ID_SCHEDULE { get;set; }

        public GetCheckItemMappingDetailIP()
        {
            pkId = string.Empty;
            modelcod = string.Empty;
            PK_ID_SCHEDULE = null;
        }     
    }
}
