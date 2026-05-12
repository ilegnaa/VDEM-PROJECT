using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefectRespMaster
{
    [DataContract]
    public class GetDefectRespListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> defectRespMaster { get; set; }

        public GetDefectRespListOP()
        {
            defectRespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
        }
    }
}
