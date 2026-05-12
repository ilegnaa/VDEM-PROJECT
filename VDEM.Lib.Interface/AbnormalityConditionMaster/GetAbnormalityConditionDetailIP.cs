using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.AbnormalityConditionMaster
{
    [DataContract]
    public class GetAbnormalityConditionDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetAbnormalityConditionDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
