using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class GetUserListIP : InputDto
    {   
        [DataMember]
        public string userId { get; set; }

        [DataMember]
        public string shift { get; set; }
        
        [DataMember]
        public string division { get; set; }
        
        [DataMember]
        public string plantCode { get; set; }
        
        [DataMember]
        public string department { get; set; }
        
        [DataMember]
        public string role { get; set; }
        
        [DataMember]
        public string lineSection { get; set; }
        
        [DataMember]
        public string activeStatus { get; set; }

        [DataMember]
        public string userName { get; set; }

        [DataMember]
        public string accessLevel { get; set; }

        [DataMember]
        public string functionAccess { get; set; }
        public GetUserListIP()
        {
            userId = string.Empty;
            shift = string.Empty;
            division = string.Empty;
            plantCode = string.Empty;
            department = string.Empty;
            role = string.Empty;
            lineSection = string.Empty;
            activeStatus = string.Empty;
            userName = string.Empty;
            accessLevel = string.Empty;
            functionAccess = string.Empty;
        }
    }
}
