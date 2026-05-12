using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectRespMaster
{
    [DataContract]
    public class PutDefectRespEditIP : InputDto
    {
        [DataMember]
        public TB_M_DEFECT_RESP_MASTER defectRespMaster { get; set; }

        public PutDefectRespEditIP()
        {
            defectRespMaster = new TB_M_DEFECT_RESP_MASTER();
        }
    }
}
