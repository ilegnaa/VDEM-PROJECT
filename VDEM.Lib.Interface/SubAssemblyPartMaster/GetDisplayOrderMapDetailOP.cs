using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class GetDisplayOrderMapDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_PART_MASTER> grpsubasemblydata { get; set; }

        public GetDisplayOrderMapDetailOP()
        {
            grpsubasemblydata = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
        }
    }
}