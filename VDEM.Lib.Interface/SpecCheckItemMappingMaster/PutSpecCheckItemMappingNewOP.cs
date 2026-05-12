using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class PutSpecCheckItemMappingNewOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MAPPING> SpecCheckItemMapMaster { get; set; }

        public PutSpecCheckItemMappingNewOP()
        {
            SpecCheckItemMapMaster = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
        }
    }
}
