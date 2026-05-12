using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ShiftTimingMaster
{
    [DataContract]
    public class PutShiftTimingListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SHIFT_TIMING_MASTER> shiftTimingMaster { get; set; }

        public PutShiftTimingListOP()
        {
            shiftTimingMaster = new List<TB_M_SHIFT_TIMING_MASTER>();
        }
    }
}
