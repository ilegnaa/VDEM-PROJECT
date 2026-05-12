using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class PutProcessMappingNewOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_GROUP_MAP> processMapMaster { get; set; }

        public PutProcessMappingNewOP()
        {
            processMapMaster = new List<TB_M_PROCESS_GROUP_MAP>();
        }
    }
}
