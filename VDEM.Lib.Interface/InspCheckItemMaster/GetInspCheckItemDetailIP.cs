using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.InspCheckItemMaster
{
    [DataContract]
    public class GetInspCheckItemDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string checkItemImagePath { get; set; }
        public GetInspCheckItemDetailIP()
        {
            pkId = string.Empty;
            applicationPath = string.Empty;
            checkItemImagePath = string.Empty;
        }
    }
}
