using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRGenerationNewOP : OutputDto
    {
        [DataMember]
        public TB_M_IQPR_GENERATION iqprGeneration { get; set; }

        public PutIQPRGenerationNewOP()
        {
            iqprGeneration = new TB_M_IQPR_GENERATION();
        }
    }
}
