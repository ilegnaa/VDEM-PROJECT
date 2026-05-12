using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRReplyNewIP : InputDto
    {
        [DataMember]
        public TB_M_IQPR_REPLY iqprReply { get; set; }

        [DataMember]
        public TB_M_IQPR_TRANSACTION iqprTransaction { get; set; }

        [DataMember]
        public string iqprReplySaveFrom { get; set; }

        public PutIQPRReplyNewIP()
        {
            iqprReply = new TB_M_IQPR_REPLY();
            iqprReplySaveFrom = string.Empty;
            iqprTransaction = new TB_M_IQPR_TRANSACTION();
        }
    }
}
