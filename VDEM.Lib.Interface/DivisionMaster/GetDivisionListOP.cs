using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DivisionMaster
{
    [DataContract]
    public class GetDivisionListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        public GetDivisionListOP()
        {
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
        }
    }
}
