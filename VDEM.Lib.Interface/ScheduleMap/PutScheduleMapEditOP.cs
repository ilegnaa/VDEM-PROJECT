using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ScheduleMap
{
    [DataContract]
    public class PutScheduleMapEditOP : OutputDto
    {
        [DataMember]
        public TB_M_SCHEDULE schedulemappingData { get; set; }
        public PutScheduleMapEditOP()
        {
            schedulemappingData = new TB_M_SCHEDULE();
        }
    }
}
