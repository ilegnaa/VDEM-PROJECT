using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HenkathenConditionMaster
{
    [DataContract]
    public class GetHenkathenConditionMasterOP : OutputDto
    {

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_HENKATHEN_CATEGORY> henkathenCategoryMaster { get; set; }

        [DataMember]
        public List<TB_M_HENKATHEN_CONDITION> henkathenConditionMaster { get; set; }



        public GetHenkathenConditionMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            henkathenCategoryMaster = new List<TB_M_HENKATHEN_CATEGORY>();
            henkathenConditionMaster = new List<TB_M_HENKATHEN_CONDITION>();
            
        }
    }
}
