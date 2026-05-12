using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.RoleMaster
{
    [DataContract]
    public class GetRoleMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_ROLE_MASTER> roleMaster { get; set; }

        [DataMember]
        public List<TB_M_COMPANY_MASTER> companyMaster { get; set; }

       

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetRoleMasterOP()
        {
            roleMaster = new List<TB_M_ROLE_MASTER>();
            companyMaster = new List<TB_M_COMPANY_MASTER>();
            
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
