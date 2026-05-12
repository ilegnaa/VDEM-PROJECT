using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class PutUserEditIP : InputDto
    {
        [DataMember]
        public TB_M_USER_MASTER userMaster { get; set; }

        public PutUserEditIP()
        {
            userMaster = new TB_M_USER_MASTER();
        }
    }
}
