using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class PutDislayOrderMapNewOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_PART_MASTER> grpsubasemblydata { get; set; }


        public PutDislayOrderMapNewOP()
        {
            grpsubasemblydata = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
        }
    }
}
