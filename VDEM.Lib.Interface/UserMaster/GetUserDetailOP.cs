using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class GetUserDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_USER_MASTER userMaster { get; set; }

        public GetUserDetailOP()
        {
            userMaster = new TB_M_USER_MASTER();
        }
    }
}
