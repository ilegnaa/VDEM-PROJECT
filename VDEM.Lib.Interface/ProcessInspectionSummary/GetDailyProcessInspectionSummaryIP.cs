using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.ProcessInspectionSummary
{
    [DataContract]
    public class GetDailyProcessInspectionSummaryIP : InputDto
    {
        [DataMember]
        public int shiftId { get; set; }
        [DataMember]
        public int isSubAssy { get; set; }
        public GetDailyProcessInspectionSummaryIP()
        {
            userId = string.Empty;
            shiftId = 0;
            processCode = string.Empty;
            isSubAssy = 0;
        }
    }
}
