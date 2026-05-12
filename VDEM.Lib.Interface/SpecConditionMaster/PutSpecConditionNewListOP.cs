using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecConditionMaster
{
    [DataContract]
    public class PutSpecConditionNewListOP : OutputDto
    {
        [DataMember]
        public TB_M_SPEC_CONDITION specConditionMaster { get; set; }

        public PutSpecConditionNewListOP()
        {
            specConditionMaster = new TB_M_SPEC_CONDITION();
        }
    }
}
