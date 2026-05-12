using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class GetUserMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_ROLE_MASTER> roleMaster { get; set; }

        [DataMember]
        public List<TB_M_COMPANY_MASTER> companyMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> departmentMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_USER_MASTER> userMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetUserMasterOP()
        {
            roleMaster = new List<TB_M_ROLE_MASTER>();
            companyMaster = new List<TB_M_COMPANY_MASTER>();
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
            userMaster = new List<TB_M_USER_MASTER>();
        }
    }
}
