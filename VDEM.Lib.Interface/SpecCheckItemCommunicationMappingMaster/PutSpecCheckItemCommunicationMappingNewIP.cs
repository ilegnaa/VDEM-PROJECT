using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class PutSpecCheckItemCommunicationMappingNewIP : InputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_SPEC_CONDITION_MAP> SpecCheckItemCommunicationMapMaster { get; set; }

        public PutSpecCheckItemCommunicationMappingNewIP()
        {
            SpecCheckItemCommunicationMapMaster = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
        }
    }
}
