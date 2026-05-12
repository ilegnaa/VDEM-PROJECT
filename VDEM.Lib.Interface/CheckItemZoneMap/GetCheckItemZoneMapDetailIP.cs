using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.CheckItemZoneMap
{
    [DataContract]
    public class GetCheckItemZoneMapDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetCheckItemZoneMapDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
