using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMaster
{
    [DataContract]
    public class PutSpecCheckItemListIP : InputDto
    {
        [DataMember]
        public string applicationPath { get; set; }
        [DataMember]
        public string imageBulkUploadLocation { get; set; }
        [DataMember]
        public string defaultSpecConImgLocation { get; set; }

        [DataMember]
        public string specItemImagePath { get; set; }
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CONDITION> specConditionMaster { get; set; }

        public PutSpecCheckItemListIP()
        {
            applicationPath = string.Empty;
            imageBulkUploadLocation = string.Empty;
            specItemImagePath = string.Empty;
            defaultSpecConImgLocation = string.Empty;
            specCheckItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            specConditionMaster = new List<TB_M_SPEC_CONDITION>();
        }
    }
}
