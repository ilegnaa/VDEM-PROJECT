using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ManualMaster
{
    [DataContract]
    public class GetManualMasterListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MANUAL_MASTER> ManualMaster { get; set; }

        public GetManualMasterListOP()
        {
            ManualMaster = new List<TB_M_MANUAL_MASTER>();
        }
    }
}
