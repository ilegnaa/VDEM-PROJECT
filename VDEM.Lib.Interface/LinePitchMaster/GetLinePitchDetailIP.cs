using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.LinePitchMaster
{
    [DataContract]
    public class GetLinePitchDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetLinePitchDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
