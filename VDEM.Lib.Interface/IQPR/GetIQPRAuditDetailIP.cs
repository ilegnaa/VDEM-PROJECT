using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRAuditDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetIQPRAuditDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
