using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.PendingSummaryDetail
{
    [DataContract]
    public class GetPendingSummaryDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PENDING_SUMMARY> tB_M_PENDING_SUMMARY { get; set; } // Updated property type

        [DataMember]
        public bool isAPIResponseValid { get; set; }

        public GetPendingSummaryDetailOP()
        {
            
            isAPIResponseValid = false;
        }
    }
}
