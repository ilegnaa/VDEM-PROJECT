using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LinePitchMaster
{
    [DataContract]
    public class GetLinePitchMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> departmentMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_PITCH_MASTER> pitchMaster { get; set; }

        [DataMember]
        public List<TB_M_COMPANY_MASTER> companyMaster { get; set; }

        public GetLinePitchMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
            pitchMaster = new List<TB_M_LINE_PITCH_MASTER>();
            companyMaster = new List<TB_M_COMPANY_MASTER>();
        }
    }
}
