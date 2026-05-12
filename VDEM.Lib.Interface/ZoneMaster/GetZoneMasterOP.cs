using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ZoneMaster
{
    [DataContract]
    public class GetZoneMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_ZONE_MASTER> zoneMaster { get; set; }

   

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetZoneMasterOP()
        {
            zoneMaster = new List<TB_M_ZONE_MASTER>();
         
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
