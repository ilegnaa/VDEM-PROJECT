using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SuffixMaster
{
    [DataContract]
    public class GetSuffixDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_SUFFIX_MASTER suffixMaster { get; set; }

        public GetSuffixDetailOP()
        {
            suffixMaster = new TB_M_SUFFIX_MASTER();
        }
    }
}
