using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleInspection
{
    [DataContract]
    public class PostInspectionDefectsDetailsOP : OutputDto
    {
        [DataMember]
        public string Next_RC_ProcessCode { get; set; }
        [DataMember]
        public int scanHistoryId { get; set; }
        [DataMember]
        public int Next_Process_Applicableid { get; set; }
        [DataMember]
        public bool IS_MOBILE_SYNC_PENDING { get; set; }
        [DataMember]
        public bool IS_QHOLD_DEFECT_CREATED { get; set; }
        [DataMember]
        public bool SCAN_HISTORY_ENTRY { get; set; }
        [DataMember]
        public decimal SCHEDULE_YEAR { get; set; }

        [DataMember]
        public string SCHEDULE_SEQUENCE { get; set; }


        public PostInspectionDefectsDetailsOP()
        {
            Next_RC_ProcessCode = string.Empty;
            scanHistoryId = 0;
            Next_Process_Applicableid = 0;
            IS_MOBILE_SYNC_PENDING = false;
            IS_QHOLD_DEFECT_CREATED = false;
            SCAN_HISTORY_ENTRY = false;
            SCHEDULE_YEAR = 0;
            SCHEDULE_SEQUENCE = string.Empty;
        }
    }
}
