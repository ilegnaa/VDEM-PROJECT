using System.Runtime.Serialization;
using System.Collections.Generic;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class PutDislayOrderMapNewIP : InputDto
    {
        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_PART_MASTER> grpsubasemblydata { get; set; }

        [DataMember]
        public bool isRemove { get; set; }

        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string pkIdModel { get; set; }

        public PutDislayOrderMapNewIP()
        {
            grpsubasemblydata = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            isRemove = false;
            pkId = string.Empty;
            pkIdModel = string.Empty;
        }
    }
}
