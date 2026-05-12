using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRReplyDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_IQPR_REPLY iqprReply { get; set; }

        [DataMember]
        public TB_M_IQPR_STATUS iqprStatus { get; set; }
        
        [DataMember]
        public TB_M_IQPR_GENERATION iqprGen { get; set; }

        [DataMember]
        public IQPR_HEADER_DATA headerData { get; set; }

        public GetIQPRReplyDetailOP()
        {
            iqprReply = new TB_M_IQPR_REPLY();
            iqprStatus = new TB_M_IQPR_STATUS();
            iqprGen = new TB_M_IQPR_GENERATION();
            headerData = new IQPR_HEADER_DATA();
        }
    }
}
