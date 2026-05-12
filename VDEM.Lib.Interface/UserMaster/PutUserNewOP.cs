using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class PutUserNewOP : OutputDto
    {
        [DataMember]
        public TB_M_USER_MASTER userMaster { get; set; }

        public PutUserNewOP()
        {
            userMaster = new TB_M_USER_MASTER();
        }
    }
}
