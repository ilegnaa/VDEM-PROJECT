using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ExportSpecCheckItemMaster
{
    [DataContract]
    public class PutSpecCopyDataIP : InputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> inspSpecItemMaster { get; set; }
        [DataMember]
        public List<TB_M_SPEC_CONDITION> specConditionMaster { get; set; }

        [DataMember]
        public string inspectionLinePkId { get; set; }

        [DataMember]
        public string modelPkId { get; set; }

        [DataMember]
        public string Searchmodel { get; set; }
        [DataMember]
        public string Searchline { get; set; }
        [DataMember]
        public string DivisionPkid { get; set; }

        [DataMember]
        public string updateBy { get; set; }

        [DataMember]
        public List<int> Pkids { get; set; }
        [DataMember]
        public bool CopyPhoto { get; set; }
        [DataMember]
        public List<string> CheckItems { get; set; }
        [DataMember]
        public string Plantcode { get; set; }

        public PutSpecCopyDataIP()
        {
            inspSpecItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            inspectionLinePkId = string.Empty;
            modelPkId = string.Empty;
            DivisionPkid = string.Empty;
            updateBy = string.Empty;
            CopyPhoto = false;
            Searchmodel=string.Empty;
            Plantcode = string.Empty;
            Searchline = string.Empty;
        }
    }
}
