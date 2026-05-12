using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SuffixMaster
{
    [DataContract]
    public class PutSuffixEditIP : InputDto
    {
        [DataMember]
        public TB_M_SUFFIX_MASTER suffixMaster { get; set; }

        public PutSuffixEditIP()
        {
            suffixMaster = new TB_M_SUFFIX_MASTER();
        }
    }
}
