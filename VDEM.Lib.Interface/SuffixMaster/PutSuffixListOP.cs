using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SuffixMaster
{
    [DataContract]
    public class PutSuffixListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }

        public PutSuffixListOP()
        {
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
        }
    }
}
