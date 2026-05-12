using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemFamily
{
    [DataContract]
    public class GetSpecCheckItemFamilyDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPECITEM_FAMILY> specFamilyMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemMaster { get; set; }
        
        public GetSpecCheckItemFamilyDetailOP()
        {
            specFamilyMaster = new List<TB_M_SPECITEM_FAMILY>();
            specCheckItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
        }
    }
}