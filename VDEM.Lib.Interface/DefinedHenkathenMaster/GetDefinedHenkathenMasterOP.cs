using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefinedHenkathenMaster
{
    [DataContract]
    public class GetDefinedHenkathenMasterOP : OutputDto
    {

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_HENKATHEN_CATEGORY> henkathenCategoryMaster { get; set; }

        [DataMember]
        public List<TB_M_HENKATHEN_CONDITION> henkathenConditionMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFINED_HENKATHEN> definedHenkathenMaster { get; set; }


        public GetDefinedHenkathenMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            henkathenCategoryMaster = new List<TB_M_HENKATHEN_CATEGORY>(); 
            henkathenConditionMaster = new List<TB_M_HENKATHEN_CONDITION>();
            definedHenkathenMaster = new List<TB_M_DEFINED_HENKATHEN>();            
        }
    }
}
