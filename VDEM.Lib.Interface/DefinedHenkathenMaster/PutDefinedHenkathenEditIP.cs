using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefinedHenkathenMaster
{
    [DataContract]
    public class PutDefinedHenkathenEditIP : InputDto
    {
        [DataMember]
        public TB_M_DEFINED_HENKATHEN definedHenkathenMaster { get; set; }

        [DataMember]
        public string photoFile { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string definedHenkathenImagePath { get; set; }

        public PutDefinedHenkathenEditIP()
        {
            definedHenkathenMaster = new TB_M_DEFINED_HENKATHEN();
            photoFile = string.Empty;
            applicationPath = string.Empty;
            definedHenkathenImagePath = string.Empty;
        }
    }
}
