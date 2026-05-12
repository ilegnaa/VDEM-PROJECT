using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.PlantMaster
{
    [DataContract]
    public class GetPlantListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetPlantListOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
