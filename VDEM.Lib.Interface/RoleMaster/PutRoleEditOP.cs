using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.RoleMaster
{
    [DataContract]
    public class PutRoleEditOP : OutputDto
    {
        [DataMember]
        public TB_M_ROLE_MASTER roleMaster { get; set; }

        public PutRoleEditOP()
        {
            roleMaster = new TB_M_ROLE_MASTER();
        }
    }
}
