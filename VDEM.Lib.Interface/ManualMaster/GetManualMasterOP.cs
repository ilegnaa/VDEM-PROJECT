using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ManualMaster
{
    [DataContract]
    public class GetManualMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MANUAL_MASTER> ManualMaster { get; set; }


        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetManualMasterOP()
        {
            ManualMaster = new List<TB_M_MANUAL_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
