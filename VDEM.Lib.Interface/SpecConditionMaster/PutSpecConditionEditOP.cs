using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecConditionMaster
{
    [DataContract]
    public class PutSpecConditionEditOP : OutputDto
    {
        [DataMember]
        public TB_M_SPEC_CONDITION specConditionMaster { get; set; }

        public PutSpecConditionEditOP()
        {
            specConditionMaster = new TB_M_SPEC_CONDITION();
        }
    }
}
