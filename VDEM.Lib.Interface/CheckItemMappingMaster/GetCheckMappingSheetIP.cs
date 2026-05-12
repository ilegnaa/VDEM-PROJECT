using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckMappingSheetIP : InputDto
    {
        [DataMember]
        public string suffix { get; set; }
        [DataMember]
        public string color { get; set; }
        [DataMember]
        public string manual { get; set; }
        [DataMember]
        public string lineId { get; set; }
        [DataMember]
        public string processId { get; set; }
        [DataMember]
        public string areaMainId { get; set; }
        [DataMember]
        public string katashikiCode { get; set; }
        [DataMember]
        public string areaElementId { get; set; }
        [DataMember]
        public decimal modelPkId { get; set; }
        [DataMember]
        public bool isFromSchedule { get; set; }
        [DataMember]
        public string ACTIVE_STATUS { get; set; }
        [DataMember]
        public bool IsModified { get; set; }
        [DataMember]
        public string ModifiedBy { get; set; }
        [DataMember]
        public string ModifyDes { get; set; }
        [DataMember]
        public bool IsSameSchedule { get; set; }
        [DataMember]
        public decimal PK_ID_SCHEDULE { get; set; }
        [DataMember]
        public decimal ScheduleProcess { get; set; }
        public GetCheckMappingSheetIP()
        {
            suffix = string.Empty;
            color = string.Empty;
            manual = string.Empty;
            lineId = string.Empty;
            processId = string.Empty;
            areaMainId = string.Empty;
            katashikiCode = string.Empty;
            areaElementId = string.Empty;
            modelPkId = 0;
            ACTIVE_STATUS = string.Empty;
            IsModified = false;
            ModifiedBy = string.Empty;
            ModifyDes = string.Empty;
            IsSameSchedule = false;
            PK_ID_SCHEDULE = 0;
            ScheduleProcess = 0;
        }
    }
}

