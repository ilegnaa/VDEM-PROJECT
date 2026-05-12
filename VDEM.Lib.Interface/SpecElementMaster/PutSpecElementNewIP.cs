using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecElementMaster
{
    [DataContract]
    public class PutSpecElementNewIP : InputDto
    {
        [DataMember]
        public TB_M_SPEC_ELEMENT_MASTER specElementMaster { get; set; }

        public PutSpecElementNewIP()
        {
            specElementMaster = new TB_M_SPEC_ELEMENT_MASTER();
        }
    }
}
