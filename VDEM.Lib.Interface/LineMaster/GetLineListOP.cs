using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LineMaster
{
    [DataContract]
    public class GetLineListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public int divisionId { get; set; }

        public GetLineListOP()
        {
            lineMaster = new List<TB_M_LINE_MASTER>();
            divisionId = 0;
        }
    }
}