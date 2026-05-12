using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class PutUserListIP : InputDto
    {
        [DataMember]
        public List<TB_M_USER_MASTER> userMaster { get; set; }

        public PutUserListIP()
        {
            userMaster = new List<TB_M_USER_MASTER>();
        }
    }
}
