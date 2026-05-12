using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemFamily
{
    [DataContract]
    public class GetSpecCheckItemFamilyMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_SPECITEM_FAMILY> specFamilyMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CONDITION> specConMaster { get; set; }

        [DataMember]
        public List<decimal> familyIds { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> suffixMaster { get; set; } 

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        public GetSpecCheckItemFamilyMasterOP()
        {
            modelMaster = new List<TB_M_MODEL_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            specFamilyMaster = new List<TB_M_SPECITEM_FAMILY>();
            specCheckItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            specConMaster = new List<TB_M_SPEC_CONDITION>();
            familyIds = new List<decimal>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            suffixMaster = new List<TB_M_MANUAL_SFX_MAP>();
        }
    }
}