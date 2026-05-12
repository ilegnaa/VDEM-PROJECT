using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class GetUserListForDownloadOP : OutputDto
    {
        [DataMember]
        public List<user> userMaster { get; set; }

        public GetUserListForDownloadOP()
        {
            userMaster = new List<user>();
        }
    }

    public class user
    {
        public string userId { get; set; }
        public string userName { get; set; }
        public string roleName { get; set; }
        public string webUserAccess { get; set; }
        public string mobileFunctionAccess { get; set; }
        public string shiftName { get; set; }
        public string lineName { get; set; }
        public string departmentName { get; set; }
        public string divisionName { get; set; }
        public string plantName { get; set; }
        public string companyName { get; set; }
        public string isActive { get; set; }
    }
}
