using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.PlantMaster
{
    [DataContract]
    public class PutPlantEditOP : OutputDto
    {
        [DataMember]
        public TB_M_PLANT_MASTER plantMaster { get; set; }

        public PutPlantEditOP()
        {
            plantMaster = new TB_M_PLANT_MASTER();
        }
    }
}
