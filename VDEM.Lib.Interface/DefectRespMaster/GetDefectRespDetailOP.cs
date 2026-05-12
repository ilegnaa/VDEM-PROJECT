using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectRespMaster
{
    [DataContract]
    public class GetDefectRespDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_DEFECT_RESP_MASTER defectRespMaster { get; set; }

        public GetDefectRespDetailOP()
        {
            defectRespMaster = new TB_M_DEFECT_RESP_MASTER();
        }
    }
}
