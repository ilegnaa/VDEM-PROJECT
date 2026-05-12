using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LinePitchMaster
{
    [DataContract]
    public class GetLinePitchDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_LINE_PITCH_MASTER linePitchMaster { get; set; }

        public GetLinePitchDetailOP()
        {
            linePitchMaster = new TB_M_LINE_PITCH_MASTER();
        }
    }
}
