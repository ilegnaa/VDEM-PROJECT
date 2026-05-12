using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRAuditDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_IQPR_AUDIT iqprAudit { get; set; }

        [DataMember]
        public TB_M_IQPR_STATUS iqprStatus { get; set; }

        [DataMember]
        public IQPR_HEADER_DATA headerData { get; set; }

        [DataMember]
        public string shiftCode { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }
        public GetIQPRAuditDetailOP()
        {
            iqprAudit = new TB_M_IQPR_AUDIT();
            iqprStatus = new TB_M_IQPR_STATUS();
            headerData = new IQPR_HEADER_DATA();
            shiftCode = string.Empty;
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
        }
    }
}
