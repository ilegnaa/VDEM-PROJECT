using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemMappingDeleteIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string UserId { get; set; }

        [DataMember]
        public decimal?PK_ID_SCHEDULE { get;set; }

        [DataMember]
        public bool IsScheduleEdit { get;set; }
        public GetCheckItemMappingDeleteIP()
        {
            pkId = string.Empty;
            PK_ID_SCHEDULE = null;
            IsScheduleEdit = false;
        }
    }
}
