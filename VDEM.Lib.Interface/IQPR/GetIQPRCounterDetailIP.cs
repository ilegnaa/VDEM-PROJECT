using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRCounterDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetIQPRCounterDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
