using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ShiftMaster
{
    [DataContract]
    public class GetShiftListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        public GetShiftListOP()
        {
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
        }
    }
}
