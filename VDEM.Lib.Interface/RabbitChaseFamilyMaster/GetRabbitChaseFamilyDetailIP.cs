using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.RabbitChaseFamilyMaster
{
    [DataContract]
    public class GetRabbitChaseFamilyDetailIP : InputDto
    {
        [DataMember]
        public string pkid { get; set; }

        public GetRabbitChaseFamilyDetailIP()
        {
            pkid = string.Empty;
        }
    }
}
