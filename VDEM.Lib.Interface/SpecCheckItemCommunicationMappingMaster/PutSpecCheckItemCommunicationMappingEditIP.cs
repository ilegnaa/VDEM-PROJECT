using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class PutSpecCheckItemCommunicationMappingEditIP : InputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_SPEC_CONDITION_MAP> SpecCheckItemCommunicationMapMaster { get; set; }

        [DataMember]
        public List<DelObject> delValues { get; set; }

        [DataMember]
        public string plantName { get; set; }

        [DataMember]
        public List<string> pkIds { get; set; }

        public PutSpecCheckItemCommunicationMappingEditIP()
        {
            SpecCheckItemCommunicationMapMaster = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            delValues = new List<DelObject>();
            plantName = string.Empty;
            pkIds = new List<string>(); 
        }
    }

    [DataContract]
    public class DelObject
    {
        [DataMember]
        public string specItemPkid { get; set; }

        [DataMember]
        public string specConditionPkid { get; set; }

        public DelObject()
        {
            specItemPkid = string.Empty;
            specConditionPkid = string.Empty;
        }
    }
}
