using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class PutSpecCheckItemMappingEditOP : OutputDto
    {
        [DataMember]
        public TB_M_SPEC_CHECKLIST_MAPPING SpecCheckItemMapMaster { get; set; }

        [DataMember]
        public List<SuffixColorList> returnList { get; set; }

        public PutSpecCheckItemMappingEditOP()
        {
            SpecCheckItemMapMaster = new TB_M_SPEC_CHECKLIST_MAPPING();
            returnList = new List<SuffixColorList>();
        }
    }

    public class SuffixColorList
    {
        public string suffix { get; set; }

        public string color { get; set; }

        public string process { get; set; }

        public string specitem { get; set; }

        public string manual { get; set; }

        public SuffixColorList()
        {
            suffix = string.Empty;
            color = string.Empty;
            process = string.Empty;
            specitem = string.Empty;
        }
    }
}
