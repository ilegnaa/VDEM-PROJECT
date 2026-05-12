using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectRankMaster
{
    [DataContract]
    public class GetDefectRankMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> defectRankMaster { get; set; }
     
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetDefectRankMasterOP()
        {
            defectRankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
          
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
