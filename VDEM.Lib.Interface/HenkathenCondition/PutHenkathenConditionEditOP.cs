using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HenkathenConditionMaster
{
    [DataContract]
    public class PutHenkathenConditionEditOP : OutputDto
    {
        [DataMember]
        public TB_M_HENKATHEN_CONDITION henkathenCondition { get; set; }

        public PutHenkathenConditionEditOP()
        {
            henkathenCondition = new TB_M_HENKATHEN_CONDITION();
        }
    }
}
