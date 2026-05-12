using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class PutUserNewIP : InputDto
    {
        [DataMember]
        public TB_M_USER_MASTER userMaster { get; set; }

        public PutUserNewIP()
        {
            userMaster = new TB_M_USER_MASTER();
        }
    }
}
