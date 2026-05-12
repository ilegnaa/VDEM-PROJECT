using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRStatusUpdateOP : OutputDto
    {
        [DataMember]
        public TB_M_IQPR_STATUS iqprStatus { get; set; }

        public PutIQPRStatusUpdateOP()
        {
            iqprStatus = new TB_M_IQPR_STATUS();
        }
    }
}
