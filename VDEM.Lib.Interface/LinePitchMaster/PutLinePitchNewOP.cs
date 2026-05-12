using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LinePitchMaster
{
    [DataContract]
    public class PutLinePitchNewOP : OutputDto
    {
        [DataMember]
        public TB_M_LINE_PITCH_MASTER linePitchMaster { get; set; }

        public PutLinePitchNewOP()
        {
            linePitchMaster = new TB_M_LINE_PITCH_MASTER();
        }
    }
}
