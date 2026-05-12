using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LineMaster
{
    [DataContract]
    public class PutLineNewIP : InputDto
    {
        [DataMember]
        public TB_M_LINE_MASTER lineMaster { get; set; }

        [DataMember]
        public TB_M_LINE_SFX_MAP lineSfxMap { get; set; }

        public PutLineNewIP()
        {
            lineMaster = new TB_M_LINE_MASTER();
            lineSfxMap = new TB_M_LINE_SFX_MAP();
        }
    }
}
