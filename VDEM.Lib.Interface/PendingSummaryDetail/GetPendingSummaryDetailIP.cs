using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.PendingSummaryDetail
{
   public class GetPendingSummaryDetailIP :InputDto
    {
        [DataMember]
        public int lineID { get; set; }
        [DataMember]
        public int processID { get; set; }
        [DataMember]
        public int groupID { get; set; }
        [DataMember]
        public bool isSubAssy { get; set; }
        [DataMember]
        public int SyncDataExpiryDays { get; set; }



        public GetPendingSummaryDetailIP()
        {
            lineID = 0;
            processID = 0;
            groupID = 0;
            isSubAssy = false;
        }
    }

}
