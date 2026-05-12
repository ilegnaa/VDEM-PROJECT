using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HenkathenConditionMaster
{
    [DataContract]
    public class GetHenkathenConditionListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_HENKATHEN_CONDITION> henkathenConditionMaster { get; set; }

        public GetHenkathenConditionListOP()
        {
            henkathenConditionMaster = new List<TB_M_HENKATHEN_CONDITION>();
        }
    }
}
