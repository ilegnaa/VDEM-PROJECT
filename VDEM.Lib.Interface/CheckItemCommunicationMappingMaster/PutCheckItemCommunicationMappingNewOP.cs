using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class PutCheckItemCommunicationMappingNewOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_AB_COND_MAP> checkItemCommunicationMapMaster { get; set; }

        public PutCheckItemCommunicationMappingNewOP()
        {
            checkItemCommunicationMapMaster = new List<TB_M_PROCESS_AB_COND_MAP>();
        }
    }
}
