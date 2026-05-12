using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectRespMaster
{
    [DataContract]
    public class PutDefectRespNewIP : InputDto
    {
        [DataMember]
        public TB_M_DEFECT_RESP_MASTER defectRespMaster { get; set; }

        public PutDefectRespNewIP()
        {
            defectRespMaster = new TB_M_DEFECT_RESP_MASTER();
        }
    }
}
