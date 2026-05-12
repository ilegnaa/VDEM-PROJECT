using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemCommunicationMappingMasterOP : OutputDto
    {

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> deptMaster { get; set; }


        [DataMember]
        public List<TB_M_SPEC_ELEMENT_MASTER> specElementMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CONDITION> specConMaster { get; set; }
        [DataMember]
        public List<TB_M_PROCESS_SPEC_CONDITION_MAP> specConditionCommunicationMapMaster { get; set; }


        public GetSpecCheckItemCommunicationMappingMasterOP()
        {
            deptMaster = new List<TB_M_USER_DEPT_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            specElementMaster = new List<TB_M_SPEC_ELEMENT_MASTER>();
            specCheckItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            specConMaster = new List<TB_M_SPEC_CONDITION>();
            specConditionCommunicationMapMaster = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
        }
    }

}
