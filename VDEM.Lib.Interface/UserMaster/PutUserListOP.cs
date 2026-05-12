using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class PutUserListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_USER_MASTER> userMaster { get; set; }

        public PutUserListOP()
        {
            userMaster = new List<TB_M_USER_MASTER>();
        }
    }
}
