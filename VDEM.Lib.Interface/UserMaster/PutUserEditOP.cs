using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class PutUserEditOP : OutputDto
    {
        [DataMember]
        public TB_M_USER_MASTER userMaster { get; set; }

        public PutUserEditOP()
        {
            userMaster = new TB_M_USER_MASTER();
        }
    }
}
