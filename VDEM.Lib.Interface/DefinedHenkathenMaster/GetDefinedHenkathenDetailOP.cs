using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefinedHenkathenMaster
{
    [DataContract]
    public class GetDefinedHenkathenDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_DEFINED_HENKATHEN definedHenkathenMaster { get; set; }

        [DataMember]
        public TB_M_HENKATHEN_CONDITION definedHenkathenCondition { get; set; }


        [DataMember]
        public string definedHenkathenImage { get; set; }

        public GetDefinedHenkathenDetailOP()
        {
            definedHenkathenMaster = new TB_M_DEFINED_HENKATHEN();
            definedHenkathenCondition = new TB_M_HENKATHEN_CONDITION();
            definedHenkathenImage = string.Empty;
            

        }
    }
}
