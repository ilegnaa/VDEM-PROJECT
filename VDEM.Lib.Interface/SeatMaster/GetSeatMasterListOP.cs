using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SeatMaster
{
    [DataContract]
    public class GetSeatMasterListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SEAT_MASTER> seatMaster { get; set; }
       
        public GetSeatMasterListOP()
        {
            seatMaster = new List<TB_M_SEAT_MASTER>();
            

        }
    }
}
