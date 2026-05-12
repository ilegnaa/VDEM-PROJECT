using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    [DataContract]
    public class PostVehicleApplicableIdDetailsOP : OutputDto
    {
        [DataMember]
        public int APPLICABLE_ID { get; set; }

        [DataMember]
        public bool IS_MOBILE_SYNC_APPLICABLE { get; set; }

        [DataMember]
        public decimal SCHEDULE_YEAR { get; set; }

        [DataMember]
        public string SCHEDULE_SEQUENCE { get; set; }
        [DataMember]
        public bool SCAN_HISTORY_ENTRY { get; set; }
    }
}
