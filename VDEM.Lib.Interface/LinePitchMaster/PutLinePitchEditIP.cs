using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LinePitchMaster
{
    [DataContract]
    public class PutLinePitchEditIP : InputDto
    {
        [DataMember]
        public TB_M_LINE_PITCH_MASTER linePitchMaster { get; set; }

        public PutLinePitchEditIP()
        {
            linePitchMaster = new TB_M_LINE_PITCH_MASTER();
        }
    }
}
