using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ReasonMaster
{
    [DataContract]
    public class GetReasonMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> respMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }
        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        public GetReasonMasterOP()
        {
            respMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
        }
    }
}
