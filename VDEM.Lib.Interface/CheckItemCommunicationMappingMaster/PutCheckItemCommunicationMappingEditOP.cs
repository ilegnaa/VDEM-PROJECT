using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class PutCheckItemCommunicationMappingEditOP : OutputDto
    {
        [DataMember]
        public TB_M_PROCESS_AB_COND_MAP checkItemCommunicationMapMaster { get; set; }


        public PutCheckItemCommunicationMappingEditOP()
        {
            checkItemCommunicationMapMaster = new TB_M_PROCESS_AB_COND_MAP();
        }
    }

}
