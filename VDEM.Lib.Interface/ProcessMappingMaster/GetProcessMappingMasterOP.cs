using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class GetProcessMappingMasterOP : OutputDto
    {
        
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }
        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> deptMaster { get; set; }
        
        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisonMaster { get; set; }
        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_GROUP_MASTER> groupMaster { get; set; }

        public GetProcessMappingMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            deptMaster = new List<TB_M_USER_DEPT_MASTER>();
            divisonMaster = new List<TB_M_DIVISION_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            groupMaster = new List<TB_M_GROUP_MASTER>();
       }
    }
}
