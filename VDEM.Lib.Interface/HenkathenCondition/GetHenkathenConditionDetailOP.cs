using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HenkathenConditionMaster
{
    [DataContract]
    public class GetHenkathenConditionDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_HENKATHEN_CONDITION henkathenCondition { get; set; }

        public GetHenkathenConditionDetailOP()
        {
            henkathenCondition = new TB_M_HENKATHEN_CONDITION();
        }
    }
}
