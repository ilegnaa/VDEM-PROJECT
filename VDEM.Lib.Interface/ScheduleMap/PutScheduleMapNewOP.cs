using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ScheduleMap
{
    [DataContract]
    public class PutScheduleMapNewOP : OutputDto
    {
        [DataMember]
        public TB_M_SCHEDULE scheduleMaster { get; set; }
        public PutScheduleMapNewOP()
        {
            scheduleMaster = new TB_M_SCHEDULE();
        }
    }
}
