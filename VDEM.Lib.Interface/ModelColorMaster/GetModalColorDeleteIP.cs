using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class GetModalColorDeleteIP : InputDto
    {
        [DataMember]
        public List<int> pkId { get; set; }
        public GetModalColorDeleteIP()
        {
            pkId = new List<int>();
        }
    }
}
