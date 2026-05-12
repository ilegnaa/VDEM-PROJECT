using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SuffixMaster
{
    [DataContract]
    public class PutSuffixEditOP : OutputDto
    {
        [DataMember]
        public TB_M_SUFFIX_MASTER suffixMaster { get; set; }

        public PutSuffixEditOP()
        {
            suffixMaster = new TB_M_SUFFIX_MASTER();
        }
    }
}
