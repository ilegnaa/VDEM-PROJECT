using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ReasonMaster
{
    [DataContract]
    public class GetReasonListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_REASON_MASTER> reasonMaster { get; set; }

        public GetReasonListOP()
        {
            reasonMaster = new List<TB_M_REASON_MASTER>();
        }
    }
}
