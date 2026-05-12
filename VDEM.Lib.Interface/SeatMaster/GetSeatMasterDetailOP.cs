using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SeatMaster
{
    [DataContract]
    public class GetSeatMasterDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_SEAT_MASTER seatMaster { get; set; }

        public GetSeatMasterDetailOP()
        {
            seatMaster = new TB_M_SEAT_MASTER();
        }
    }
}
