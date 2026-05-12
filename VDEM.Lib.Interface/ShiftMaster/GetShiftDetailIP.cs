using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ShiftMaster
{
    [DataContract]
    public class GetShiftDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetShiftDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
