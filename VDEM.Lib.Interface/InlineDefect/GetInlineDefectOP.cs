using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InlineDefect
{
    public class GetInlineDefectOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MAPPING> SpecChecklistMappings { get; set; }
        [DataMember]
        // Object to store fetched SPEC CHECKLIST MASTER data
        public TB_M_SPEC_CHECKLIST_MASTER SpecChecklistMaster { get; set; }
        [DataMember]
        // List to store fetched SPEC CONDITION data (Third Query)
        public List<TB_M_SPEC_CONDITION> SpecConditions { get; set; }

        public GetInlineDefectOP()
        {
            SpecChecklistMappings = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            SpecChecklistMaster = new TB_M_SPEC_CHECKLIST_MASTER();
            SpecConditions = new List<TB_M_SPEC_CONDITION>();
           
        }
    }
}
