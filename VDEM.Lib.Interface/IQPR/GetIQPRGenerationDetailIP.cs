using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRGenerationDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public bool hasDefect { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        public GetIQPRGenerationDetailIP()
        {
            pkId = string.Empty;
            hasDefect = false;
            applicationPath = string.Empty;
        }
    }
}
