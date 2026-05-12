using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemCommunicationMappingListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_SPEC_CONDITION_MAP> specCheckItemCommunicationMapMaster { get; set; }
        [DataMember]
        public string filePath { get; set; }

        [DataMember]
        public int RowCount { get; set; }

        public GetSpecCheckItemCommunicationMappingListOP()
        {
            specCheckItemCommunicationMapMaster = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            RowCount = 0;
            filePath = string.Empty;
        }
    }
}
