using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMaster
{
    [DataContract]
    public class PutSpecCheckItemListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemMaster { get; set; }

        public PutSpecCheckItemListOP()
        {
            specCheckItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
        }
    }
}
