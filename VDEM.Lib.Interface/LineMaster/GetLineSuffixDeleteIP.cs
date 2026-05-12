using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.LineMaster
{
    [DataContract]
    public class GetLineSuffixDeleteIP : InputDto
    {
        [DataMember]
        public List<int> pkId { get; set; }
        [DataMember]
        public string pkIdLine { get; set; }
        public GetLineSuffixDeleteIP()
        {
            pkId = new List<int>();
            pkIdLine= string.Empty;
        }
    }
}
