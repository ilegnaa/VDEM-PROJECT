using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DivisionMaster
{
    [DataContract]
    public class GetDivisionMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_COMPANY_MASTER> companyMaster { get; set; }


        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> defectRespMaster { get; set; }

        public GetDivisionMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            companyMaster = new List<TB_M_COMPANY_MASTER>();
            defectRespMaster =new  List<TB_M_DEFECT_RESP_MASTER>();
        }
    }
}
