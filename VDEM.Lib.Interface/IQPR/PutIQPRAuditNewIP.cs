using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRAuditNewIP : InputDto
    {
        [DataMember]
        public TB_M_IQPR_AUDIT iqprAudit { get; set; }

        [DataMember]
        public TB_M_IQPR_TRANSACTION iqprTransaction { get; set; }

        [DataMember]
        public bool isSaveW { get; set; }

        [DataMember]
        public bool isSaveY { get; set; }

        public PutIQPRAuditNewIP()
        {
            iqprAudit = new TB_M_IQPR_AUDIT();
            isSaveW = false;
            isSaveY = false;
            iqprTransaction = new TB_M_IQPR_TRANSACTION();
        }
    }
}
