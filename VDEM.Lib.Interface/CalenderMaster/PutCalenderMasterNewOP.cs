using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CalenderMaster
{
    [DataContract]
    public class PutCalenderMasterNewOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CALENDER_MASTER> calenderMaster { get; set; }


        public PutCalenderMasterNewOP()
        {
            calenderMaster = new List<TB_M_CALENDER_MASTER>();
        }
    }
}
