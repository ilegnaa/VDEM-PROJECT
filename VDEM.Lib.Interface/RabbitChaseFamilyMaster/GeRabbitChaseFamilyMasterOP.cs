using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.RabbitChaseFamilyMaster
{
    [DataContract]
    public class GetRabbitChaseFamilyMasterOP : OutputDto
    {

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> departmentMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_RABBITCHASE_FAMILY> rabbitChaseFamilyMaster { get; set; }

        [DataMember]
        public List<decimal> familyIds { get; set; }



        public GetRabbitChaseFamilyMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            rabbitChaseFamilyMaster = new List<TB_M_RABBITCHASE_FAMILY>();
            familyIds = new List<decimal>();
           
        }
    }
}