using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.GroupMaster
{
    [DataContract]
    public class GetGroupMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> departmentMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }
        [DataMember]
        public List<TB_M_GROUP_MASTER> groupMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }


        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_PITCH_MASTER> pitchMaster { get; set; }


        public GetGroupMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            groupMaster = new List<TB_M_GROUP_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            pitchMaster = new List<TB_M_LINE_PITCH_MASTER>();
        }
    }
}
