using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecElementMaster
{
    [DataContract]
    public class GetSpecElementDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_SPEC_ELEMENT_MASTER specElementMaster { get; set; }

        public GetSpecElementDetailOP()
        {
            specElementMaster = new TB_M_SPEC_ELEMENT_MASTER();
        }
    }
}
