using System.Runtime.Serialization;


namespace VDEM.Lib.Interface.RabbitChaseFamilyMaster
{
    [DataContract]
    public class GetRabbitChaseFamilyMasterIP : InputDto
    {
        [DataMember]
        public string plantid { get; set; }
        [DataMember]
        public string divisionid { get; set; }
        [DataMember]
        public string departmentid { get; set; }

        [DataMember]
        public string lineid { get; set; }

        public GetRabbitChaseFamilyMasterIP()
        {
            plantid = string.Empty;
            divisionid = string.Empty;
            departmentid = string.Empty;
            lineid = string.Empty;
        }
    }
}
