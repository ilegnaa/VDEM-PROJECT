using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.RabbitChaseFamilyMaster
{

    [DataContract]
    public class GetRabbitChaseFamilyListIP : InputDto
    {
        [DataMember]
        public string plantpkid { get; set; }
        [DataMember]
        public string divisionpkid { get; set; }
        [DataMember]
        public string departmentpkid { get; set; }
        [DataMember]
        public string linepkid { get; set; }

        [DataMember]
        public string familyName { get; set; }

        public GetRabbitChaseFamilyListIP()
        {
            plantpkid = string.Empty;
            divisionpkid = string.Empty;
            departmentpkid = string.Empty;
            linepkid = string.Empty;
            familyName = string.Empty;
        }
    }

}
