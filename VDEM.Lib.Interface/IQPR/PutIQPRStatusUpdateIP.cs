using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRStatusUpdateIP : InputDto
    {
        [DataMember]
        public TB_M_IQPR_STATUS iqprStatus { get; set; }

        [DataMember]
        public bool isNgCondition { get; set; }

        [DataMember]
        public string pk_id { get; set; }

        [DataMember]
        public TB_M_IQPR_TRANSACTION iqprTransaction { get; set; }

        public PutIQPRStatusUpdateIP()
        {
            iqprStatus = new TB_M_IQPR_STATUS();
            isNgCondition = false;
            pk_id = string.Empty;
            iqprTransaction = new TB_M_IQPR_TRANSACTION();
        }
    }
}
