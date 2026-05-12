using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemMappingDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MAPPING> specCheckItemMapMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CONDITION> specCheckItemCon { get; set; }

        [DataMember]
        public string lineName { get; set; }

        [DataMember]
        public string linePkId { get; set; }

        [DataMember]
        public string modelName { get; set; }

        [DataMember]
        public string plantName { get; set; }

        public GetSpecCheckItemMappingDetailOP()
        {
            specCheckItemMapMaster = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            specCheckItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            specCheckItemCon = new List<TB_M_SPEC_CONDITION>();
            lineName = string.Empty;
            linePkId = string.Empty;
            modelName = string.Empty;
            plantName = string.Empty;
        }
    }
}
