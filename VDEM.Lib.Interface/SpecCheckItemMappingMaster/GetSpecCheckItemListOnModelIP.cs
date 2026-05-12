using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemListOnModelIP : InputDto
    {
        [DataMember]
        public string ProcessPkId { get; set; }
        
        [DataMember]
        public string modelPkId { get; set; }

        [DataMember]
        public string colorPkId { get; set; }

        [DataMember]
        public string katashikiPkId { get; set; }

        [DataMember]
        public string suffixPkId { get; set; }

        [DataMember]
        public string manualPkId { get; set; }

        [DataMember]
        public int UserDivisionID { get; set; }


        [DataMember]
        public string specItemPkId { get; set; }

        [DataMember]
        public decimal PK_ID_SCHEDULE { get; set; }
        [DataMember]
        public bool IsScheduleProcess { get; set; }

        public GetSpecCheckItemListOnModelIP()
        {
            ProcessPkId = string.Empty;
            modelPkId = string.Empty;
            colorPkId = string.Empty;
            katashikiPkId = string.Empty;
            suffixPkId = string.Empty;
            manualPkId = string.Empty;
            specItemPkId = string.Empty;
            UserDivisionID = 0;
            PK_ID_SCHEDULE = 0;
            IsScheduleProcess = false;
        }
    }
}
