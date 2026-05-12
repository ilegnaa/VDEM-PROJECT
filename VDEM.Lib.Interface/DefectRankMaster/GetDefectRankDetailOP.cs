using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectRankMaster
{
    [DataContract]
    public class GetDefectRankDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_DEFECT_RANK_MASTER defectRankMaster { get; set; }

        public GetDefectRankDetailOP()
        {
            defectRankMaster = new TB_M_DEFECT_RANK_MASTER();
        }
    }
}
