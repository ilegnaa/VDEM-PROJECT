using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SuffixMaster
{
    [DataContract]
    public class PutSuffixNewIP : InputDto
    {
        [DataMember]
        public TB_M_SUFFIX_MASTER suffixMaster { get; set; }

        public PutSuffixNewIP()
        {
            suffixMaster = new TB_M_SUFFIX_MASTER();
        }
    }
}
