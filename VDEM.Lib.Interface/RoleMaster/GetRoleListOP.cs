using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.RoleMaster
{
    [DataContract]
    public class GetRoleListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_ROLE_MASTER> roleMaster { get; set; }

        public GetRoleListOP()
        {
            roleMaster = new List<TB_M_ROLE_MASTER>();
        }
    }
}
