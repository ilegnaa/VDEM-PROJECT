using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecConditionMaster
{
    [DataContract]
    public class GetSpecConditionDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_SPEC_CONDITION specConditionMaster { get; set; }

        [DataMember]
        public string specConImage { get; set; }

        public GetSpecConditionDetailOP()
        {
            specConditionMaster = new TB_M_SPEC_CONDITION();
            specConImage = string.Empty;
        }
    }
}
