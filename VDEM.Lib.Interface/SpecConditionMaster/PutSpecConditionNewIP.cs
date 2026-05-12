using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecConditionMaster
{
    [DataContract]
    public class PutSpecConditionNewIP : InputDto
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
        public string defaultSpecConImgLocation { get; set; }

        public PutSpecConditionNewIP()
        {
            specConditionMaster = new TB_M_SPEC_CONDITION();
            photoFile = string.Empty;
            applicationPath = string.Empty;
            SpecConImagePath = string.Empty;
            defaultSpecConImgLocation = string.Empty;
        }
    }
}
