using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HenkathenConditionMaster
{
    [DataContract]
    public class PutHenkathenConditionNewOP : OutputDto
    {
        [DataMember]
        public TB_M_HENKATHEN_CONDITION henkathenConditionMaster { get; set; }

        public PutHenkathenConditionNewOP()
        {
            henkathenConditionMaster = new TB_M_HENKATHEN_CONDITION();
        }
    }
}
