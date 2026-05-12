using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CalenderMaster
{
    [DataContract]
    public class GetCalenderMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_TIMING_MASTER> shiftTimingMaster { get; set; }

        [DataMember]
        public int currentYear { get; set; }

        [DataMember]
        public int previousYear { get; set; }

        [DataMember]
        public int nextYear { get; set; }

        [DataMember]
        public List<timedate> tmin  { get; set; }


        public GetCalenderMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            shiftTimingMaster = new List<TB_M_SHIFT_TIMING_MASTER>();
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            currentYear = 0;
            previousYear = 0;
            nextYear = 0;
            tmin = new List<timedate>();
            
        }
    }

    public class timedate
    {
      public   string startingdate;
      public string endingdate;
    }
}
