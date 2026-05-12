using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecConditionMaster
{
    [DataContract]
    public class PutSpecConditionEditIP : InputDto
    {
        [DataMember]
        public TB_M_SPEC_CONDITION specConditionMaster { get; set; }

        [DataMember]
        public string photoFile { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string SpecConImagePath { get; set; }

        [DataMember]
        public bool isRemove { get; set; }

        public PutSpecConditionEditIP()
        {
            specConditionMaster = new TB_M_SPEC_CONDITION();
            photoFile = string.Empty;
            applicationPath = string.Empty;
            SpecConImagePath = string.Empty;
            isRemove= false;
        }
    }
}
