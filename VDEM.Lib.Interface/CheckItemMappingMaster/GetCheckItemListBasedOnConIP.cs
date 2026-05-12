using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemListBasedOnConIP : InputDto
    {
        [DataMember]
        public string processPKId { get; set; }

        [DataMember]
        public string checkitemPKId { get; set; }

        [DataMember]
        public string modelPKId { get; set; }

        [DataMember]
        public string katashikiPkId { get; set; }

        [DataMember]
        public string suffixPkId { get; set; }

        [DataMember]
        public string manualPkId { get; set; }

        [DataMember]
        public string colorCode { get; set; }

        [DataMember]

        public decimal PK_ID_SCHEDULE { get;set; }
        [DataMember]
        public bool IsScheduleProcess { get; set; }

        public GetCheckItemListBasedOnConIP()
        {
            processPKId = string.Empty;
            katashikiPkId = string.Empty;
            suffixPkId = string.Empty;
            manualPkId = string.Empty;
            colorCode = string.Empty;
            modelPKId = string.Empty;
            checkitemPKId = string.Empty;
            PK_ID_SCHEDULE = 0;
            IsScheduleProcess = false;
        }
    }
}
