using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class GetSubAssemblyListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_PART_MASTER> subAssemblyMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }


        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        public GetSubAssemblyListOP()
        {
            subAssemblyMaster = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
        }
    }
}