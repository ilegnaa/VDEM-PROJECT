using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class PutSpecCheckItemCommunicationMappingEditOP : OutputDto
    {
        [DataMember]
        public TB_M_PROCESS_SPEC_CONDITION_MAP SpecCheckItemCommunicationMapMaster { get; set; }


        public PutSpecCheckItemCommunicationMappingEditOP()
        {
            SpecCheckItemCommunicationMapMaster = new TB_M_PROCESS_SPEC_CONDITION_MAP();
        }
    }

}
