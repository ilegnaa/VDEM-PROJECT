using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemListOnModelOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemList { get; set; }


        [DataMember]
        public TB_M_SPEC_CHECKLIST_MAPPING specCheckItem { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_SPEC_CONDITION_MAP> allMappedData { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CONDITION> specCheckItemCon { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MAPPING> specCheckItemMapMaster { get; set; }

        [DataMember]
        public bool isProblemMapped { get; set; }

        [DataMember]
        public bool isProblemMappedNotVhms { get; set; }
        public GetSpecCheckItemListOnModelOP()
        {
            specCheckItemList = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            specCheckItem= new TB_M_SPEC_CHECKLIST_MAPPING();
            specCheckItemCon = new List<TB_M_SPEC_CONDITION>();
            specCheckItemMapMaster = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            isProblemMapped = false;
            isProblemMappedNotVhms = false;
            allMappedData= new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
        }
    }
}
