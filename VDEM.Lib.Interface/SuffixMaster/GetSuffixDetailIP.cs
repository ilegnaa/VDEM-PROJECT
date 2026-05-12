using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SuffixMaster
{
    [DataContract]
    public class GetSuffixDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetSuffixDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
