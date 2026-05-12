using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ShiftTimingMaster
{
    [DataContract]
    public class PutShiftTimingListIP : InputDto
    {
        [DataMember]
        public List<TB_M_SHIFT_TIMING_MASTER> shiftTimingMaster { get; set; }

        public PutShiftTimingListIP()
        {
            shiftTimingMaster = new List<TB_M_SHIFT_TIMING_MASTER>();
        }
    }
}
