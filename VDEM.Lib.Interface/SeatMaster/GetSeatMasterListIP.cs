using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SeatMaster
{
    [DataContract]
    public class GetSeatMasterListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


        public GetSeatMasterListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
