
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CalenderMaster
{
    public class PutCalenderMasterNewIP : InputDto
    {
        [DataMember]
        public List<TB_M_CALENDER_MASTER> calenderMaster { get; set; }

        public PutCalenderMasterNewIP()
        {
            calenderMaster = new List<TB_M_CALENDER_MASTER>();
        }
    }
}
