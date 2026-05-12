using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ScheduleMap
{
    [DataContract]
    public class PutScheduleMapNewIP : InputDto
    {
        [DataMember]
        public TB_M_SCHEDULE scheduleMaster { get; set; }
        public PutScheduleMapNewIP()
        {
            scheduleMaster = new TB_M_SCHEDULE();
        }
    }
}
