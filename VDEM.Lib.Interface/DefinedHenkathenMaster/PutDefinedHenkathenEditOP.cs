using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DefinedHenkathenMaster
{
    [DataContract]
    public class PutDefinedHenkathenEditOP : OutputDto
    {
        [DataMember]
        public TB_M_DEFINED_HENKATHEN definedHenkathenMaster { get; set; }

        public PutDefinedHenkathenEditOP()
        {
            definedHenkathenMaster = new TB_M_DEFINED_HENKATHEN();
        }
    }
}
