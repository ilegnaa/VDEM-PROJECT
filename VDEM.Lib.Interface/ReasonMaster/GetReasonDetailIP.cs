using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ReasonMaster
{
    [DataContract]
    public class GetReasonDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetReasonDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
