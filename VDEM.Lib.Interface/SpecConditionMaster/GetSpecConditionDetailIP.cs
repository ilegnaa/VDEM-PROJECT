using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecConditionMaster
{
    [DataContract]
    public class GetSpecConditionDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string specConImagePath { get; set; }
        public GetSpecConditionDetailIP()
        {
            pkId = string.Empty;
            applicationPath = string.Empty;
            specConImagePath = string.Empty;
        }
    }
}
