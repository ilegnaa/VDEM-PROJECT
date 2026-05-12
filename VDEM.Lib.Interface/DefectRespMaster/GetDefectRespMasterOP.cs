using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectRespMaster
{
    [DataContract]
    public class GetDefectRespMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> defectRespMaster { get; set; }

       

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetDefectRespMasterOP()
        {
            defectRespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
           
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
