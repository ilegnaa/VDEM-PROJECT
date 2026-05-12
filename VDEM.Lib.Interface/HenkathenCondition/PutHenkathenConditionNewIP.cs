using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HenkathenConditionMaster
{
    [DataContract]
    public class PutHenkathenConditionNewIP : InputDto
    {
        [DataMember]
        public TB_M_HENKATHEN_CONDITION henkathenConditionMaster { get; set; }

        public PutHenkathenConditionNewIP()
        {
            henkathenConditionMaster = new TB_M_HENKATHEN_CONDITION();
        }
    }
}
