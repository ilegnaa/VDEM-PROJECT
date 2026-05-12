using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ScheduleMap
{
    [DataContract]
    public class GetScheduleMapDetailIP : InputDto
    {
        [DataMember]
        public TB_M_SCHEDULE scheduleMaster { get; set; }

        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string vin { get; set; }
        [DataMember]
        public string asy { get; set; }

        public GetScheduleMapDetailIP()
        {
            pkId = string.Empty;
            vin = string.Empty;
            asy = string.Empty;
        }
    }
}
