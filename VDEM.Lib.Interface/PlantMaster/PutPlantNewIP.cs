using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.PlantMaster
{
    [DataContract]
    public class PutPlantNewIP : InputDto
    {
        [DataMember]
        public TB_M_PLANT_MASTER plantMaster { get; set; }

        public PutPlantNewIP()
        {
            plantMaster = new TB_M_PLANT_MASTER();
        }
    }
}
