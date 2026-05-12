using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetCheckItemCommunicationMappingListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_AB_COND_MAP> checkItemCommunicationMapMaster { get; set; }
        [DataMember]
        public string filePath { get; set; }

        [DataMember]
        public int RowCount { get; set; }

        public GetCheckItemCommunicationMappingListOP()
        {
            checkItemCommunicationMapMaster = new List<TB_M_PROCESS_AB_COND_MAP>();
            RowCount = 0;
            filePath = string.Empty;
        }
    }
}
