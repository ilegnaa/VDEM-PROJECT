using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LineMaster
{
    [DataContract]
    public class PutLineEditOP : OutputDto
    {
        [DataMember]
        public TB_M_LINE_MASTER lineMaster { get; set; }

        public PutLineEditOP()
        {
            lineMaster = new TB_M_LINE_MASTER();
        }
    }
}
