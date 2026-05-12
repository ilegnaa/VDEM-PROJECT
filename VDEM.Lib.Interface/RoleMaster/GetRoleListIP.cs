using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.RoleMaster
{
    [DataContract]
    public class GetRoleListIP : InputDto
    {
        [DataMember]
        public string companyPkId { get; set; }

        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


        [DataMember]
        public string rolePkId { get; set; }
        
        public GetRoleListIP()
        {
            companyPkId = string.Empty;
            isActive = string.Empty;
            rolePkId = string.Empty;
            plantName = string.Empty;
           
        }
    }
}
