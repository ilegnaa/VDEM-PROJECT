using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SuffixMaster
{
    [DataContract]
    public class PutSuffixListIP : InputDto
    {
        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }

        public PutSuffixListIP()
        {
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
        }
    }
}
