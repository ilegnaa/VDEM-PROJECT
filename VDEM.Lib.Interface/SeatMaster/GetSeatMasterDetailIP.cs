using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SeatMaster
{
    [DataContract]
    public class GetSeatMasterDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetSeatMasterDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
