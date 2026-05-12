using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemMappingInfoIP : InputDto
    {
        [DataMember]
        public List<SUFFIX_MASTER> suffixMaster { get; set; }

        [DataMember]
        public bool isCheckOrSpec { get; set; }

        [DataMember]
        public string modelPkId { get; set; }

        [DataMember]
        public string ProcessPkId { get; set; }

        [DataMember]
        public string lineID { get; set; }

        [DataMember]
        public string linePkId { get; set; }

        [DataMember]
        public string ShedulePKID { get; set; }
        [DataMember]
        public bool IsModified { get; set; }
        [DataMember]
        public bool isFromSchedule { get; set; }
        [DataMember]
        public bool IsSameSchedule { get; set; }
        [DataMember]
        public decimal ScheduleProcess { get; set; }
        public GetCheckItemMappingInfoIP()
        {
            suffixMaster = new List<SUFFIX_MASTER>();
            isCheckOrSpec = false;
            modelPkId = string.Empty;
            ProcessPkId = string.Empty;
            lineID = string.Empty;
            linePkId = string.Empty;
            ShedulePKID = string.Empty;
            isFromSchedule= false;
            IsSameSchedule = false;
            IsModified = false;
            ScheduleProcess = 0;
        }
    }
    public class SUFFIX_MASTER
    {
        public decimal sufPkiD { get; set; }
        public decimal katPkiD { get; set; }
        public string suffixCode { get; set; }
        public string katskCode { get; set; }
        public SUFFIX_MASTER()
        {
            sufPkiD = 0;
            katPkiD = 0;
            suffixCode = string.Empty;
            katskCode = string.Empty;
        }
    }
}
