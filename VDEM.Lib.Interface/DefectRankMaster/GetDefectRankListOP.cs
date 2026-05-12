using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectRankMaster
{
    [DataContract]
    public class GetDefectRankListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> defectRankMaster { get; set; }

        public GetDefectRankListOP()
        {
            defectRankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
        }
    }
}
