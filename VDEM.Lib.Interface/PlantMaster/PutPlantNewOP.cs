using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.PlantMaster
{
    [DataContract]
    public class PutPlantNewOP : OutputDto
    {
        [DataMember]
        public TB_M_PLANT_MASTER plantMaster { get; set; }

        public PutPlantNewOP()
        {
            plantMaster = new TB_M_PLANT_MASTER();
        }
    }
}
