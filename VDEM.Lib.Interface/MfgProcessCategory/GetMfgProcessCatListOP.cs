using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.MfgProcessCategory
{
    [DataContract]
    public class GetMfgProcessCatListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MFG_PROCESS_CAT_MASTER> mfgProcessCatMaster { get; set; }

        public GetMfgProcessCatListOP()
        {
            mfgProcessCatMaster = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
        }
    }
}
