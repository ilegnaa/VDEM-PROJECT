using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CalenderMaster
{
    [DataContract]
    public class GetCalenderListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CALENDER_MASTER> calendarMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_TIMING_MASTER> shiftTimingMaster { get; set; }

        [DataMember]
        public List<timedate> weeklist { get; set; }


        [DataMember]
        public List<string> weekstr { get; set; }


        public GetCalenderListOP()
        {
            calendarMaster = new List<TB_M_CALENDER_MASTER>();
            weeklist = new List<timedate>();
            weekstr = new List<string>();
        }
    }
}
