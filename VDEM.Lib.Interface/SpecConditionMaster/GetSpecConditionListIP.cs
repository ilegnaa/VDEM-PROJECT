using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecConditionMaster
{
    [DataContract]
    public class GetSpecConditionListIP : InputDto
    {
        [DataMember]
        public string specPkId { get; set; }
        
        public GetSpecConditionListIP()
        {
            specPkId = string.Empty;
        }
    }
}
