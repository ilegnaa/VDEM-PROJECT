using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspCheckItemMaster
{
    [DataContract]
    public class GetInspCheckItemMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSP_CHECKITEM> CheckItemMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }
        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> departmentMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }
        public GetInspCheckItemMasterOP()
        {
            CheckItemMaster = new List<TB_M_INSP_CHECKITEM>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
        }
    }
}
