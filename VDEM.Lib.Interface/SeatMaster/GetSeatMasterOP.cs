using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SeatMaster
{
    [DataContract]
    public class GetSeatMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SEAT_MASTER> seatMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetSeatMasterOP()
        {
            seatMaster = new List<TB_M_SEAT_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
