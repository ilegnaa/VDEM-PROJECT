using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRAuditNewOP : OutputDto
    {
        [DataMember]
        public TB_M_IQPR_AUDIT iqprAudit { get; set; }

        public PutIQPRAuditNewOP()
        {
            iqprAudit = new TB_M_IQPR_AUDIT();
        }
    }
}
