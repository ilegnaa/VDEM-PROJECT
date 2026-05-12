using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMaster
{
    [DataContract]
    public class GetSpecCheckItemDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_SPEC_CHECKLIST_MASTER specCheckItemMaster { get; set; }

        [DataMember]
        public List<string> specCheckItem { get; set; }

        [DataMember]
        public string checkItemImage { get; set; }

        [DataMember]
        public bool isMapped { get; set; }

        public GetSpecCheckItemDetailOP()
        {
            specCheckItemMaster = new TB_M_SPEC_CHECKLIST_MASTER();
            specCheckItem = new List<string>();
            isMapped = true;
        }
    }
}
