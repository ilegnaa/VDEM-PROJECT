using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class PutProcessMappingNewIP : InputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_GROUP_MAP> processMapMaster { get; set; }

        public PutProcessMappingNewIP()
        {
            processMapMaster = new List<TB_M_PROCESS_GROUP_MAP>();
        }
    }
}
