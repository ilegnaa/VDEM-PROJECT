using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VinmsSearch
{
    [DataContract]
    public class GetVinmsMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster{ get; set; }

        public GetVinmsMasterOP()
        {
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            
        }
    }
}
