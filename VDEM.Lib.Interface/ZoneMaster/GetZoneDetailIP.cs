using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ZoneMaster
{
    [DataContract]
    public class GetZoneDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetZoneDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
