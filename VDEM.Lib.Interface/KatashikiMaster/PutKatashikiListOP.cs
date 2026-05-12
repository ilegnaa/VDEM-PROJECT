using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.KatashikiMaster
{
    [DataContract]
    public class PutKatashikiListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> katashikiMaster { get; set; }

        public PutKatashikiListOP()
        {
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
        }
    }
}
