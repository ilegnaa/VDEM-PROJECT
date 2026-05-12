using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class PutSpecCheckItemMappingNewIP : InputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MAPPING> SpecCheckItemMapMaster { get; set; }

        [DataMember]
        public decimal PK_ID_SCHEDULE { get;set; }

        [DataMember]
        public bool IS_COPYDATA { get; set; }
        [DataMember]
        public string SpecItemIDs { get; set; }
        [DataMember]
        public string PlantCode { get; set; }

        public PutSpecCheckItemMappingNewIP()
        {
            SpecCheckItemMapMaster = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            PK_ID_SCHEDULE = 0;
            IS_COPYDATA=false;
            PlantCode = string.Empty;
        }
    }
}
