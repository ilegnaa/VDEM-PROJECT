using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ReasonMaster
{
    [DataContract]
    public class PutReasonNewIP : InputDto
    {
        [DataMember]
        public TB_M_REASON_MASTER reasonMaster { get; set; }

        public PutReasonNewIP()
        {
            reasonMaster = new TB_M_REASON_MASTER();
        }
    }
}
