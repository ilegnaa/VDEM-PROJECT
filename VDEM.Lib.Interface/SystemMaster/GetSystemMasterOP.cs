using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SystemMaster
{
    [DataContract]
    public class GetSystemMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SYSTEM_MASTER> systemMaster { get; set; }

      

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }


        public GetSystemMasterOP()
        {
            systemMaster = new List<TB_M_SYSTEM_MASTER>();
            
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
