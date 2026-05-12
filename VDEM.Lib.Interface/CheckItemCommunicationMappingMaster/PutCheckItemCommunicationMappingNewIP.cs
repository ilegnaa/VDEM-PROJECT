using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class PutCheckItemCommunicationMappingNewIP : InputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_AB_COND_MAP> checkItemCommunicationMapMaster { get; set; }

        public PutCheckItemCommunicationMappingNewIP()
        {
            checkItemCommunicationMapMaster = new List<TB_M_PROCESS_AB_COND_MAP>();
        }
    }
}
