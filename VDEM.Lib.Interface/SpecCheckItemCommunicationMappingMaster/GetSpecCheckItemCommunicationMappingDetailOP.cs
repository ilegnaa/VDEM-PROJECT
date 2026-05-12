using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemCommunicationMappingDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_SPEC_CONDITION_MAP> specCheckItemCommunicationMapMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CONDITION> specCheckItemCon { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_GROUP_MAP> processMapMaster { get; set; }

        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> deptMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }
        [DataMember]
        public List<TB_M_PROCESS_MASTER> processList { get; set; }


        [DataMember]
        public string plantPkID { get; set; }
        [DataMember]
        public string plantName { get; set; }

        [DataMember]
        public string divisionPkID { get; set; }

        [DataMember]
        public string deptPkID { get; set; }

        [DataMember]
        public string linePkID { get; set; }


        [DataMember]
        public string lineName { get; set; }


        [DataMember]
        public string processPkID { get; set; }


        public GetSpecCheckItemCommunicationMappingDetailOP()
        {
            specCheckItemCommunicationMapMaster = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            specCheckItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            specCheckItemCon = new List<TB_M_SPEC_CONDITION>();
            processMapMaster = new List<TB_M_PROCESS_GROUP_MAP>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            deptMaster = new List<TB_M_USER_DEPT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            processList = new List<TB_M_PROCESS_MASTER>();
            plantPkID = string.Empty;
            plantName = string.Empty;
            divisionPkID = string.Empty;
            deptPkID = string.Empty;
            linePkID = string.Empty;
            lineName = string.Empty;
            processPkID = string.Empty;
        }
    }
}
