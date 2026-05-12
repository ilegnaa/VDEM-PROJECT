using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRReplyNewOP : OutputDto
    {
        [DataMember]
        public TB_M_IQPR_REPLY iqprReply { get; set; }

        public PutIQPRReplyNewOP()
        {
            iqprReply = new TB_M_IQPR_REPLY();
        }
    }
}
