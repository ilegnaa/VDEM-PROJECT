using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class GetProcessBasedOnLineOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_MASTER> processList { get; set; }

        public GetProcessBasedOnLineOP()
        {
            processList = new List<TB_M_PROCESS_MASTER>();
        }
    }
}
