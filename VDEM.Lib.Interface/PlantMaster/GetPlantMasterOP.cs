using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.PlantMaster
{
    [DataContract]
    public class GetPlantMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_COMPANY_MASTER> companyMaster { get; set; }

        public GetPlantMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            companyMaster = new List<TB_M_COMPANY_MASTER>();
        }
    }
}
