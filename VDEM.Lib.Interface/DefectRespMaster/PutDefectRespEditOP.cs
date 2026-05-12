using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectRespMaster
{
    [DataContract]
    public class PutDefectRespEditOP : OutputDto
    {
        [DataMember]
        public TB_M_DEFECT_RESP_MASTER defectRespMaster { get; set; }

        public PutDefectRespEditOP()
        {
            defectRespMaster = new TB_M_DEFECT_RESP_MASTER();
        }
    }
}
