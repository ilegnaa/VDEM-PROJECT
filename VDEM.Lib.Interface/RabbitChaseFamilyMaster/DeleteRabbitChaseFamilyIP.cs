using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.RabbitChaseFamilyMaster
{

    [DataContract]
    public class DeleteRabbitChaseFamilyIP : InputDto
    {
        [DataMember]
        public string pkid { get; set; }

        public DeleteRabbitChaseFamilyIP()
        {
            pkid = string.Empty;
        }
    }
}
