using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class GetProcessMappingListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_GROUP_MAP> processMapMaster { get; set; }

        [DataMember]
        public int RowCount { get; set; }

        public GetProcessMappingListOP()
        {
            processMapMaster = new List<TB_M_PROCESS_GROUP_MAP>();
            RowCount = 0;
        }
    }
}
