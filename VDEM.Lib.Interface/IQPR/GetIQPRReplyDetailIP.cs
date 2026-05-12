using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRReplyDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetIQPRReplyDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
