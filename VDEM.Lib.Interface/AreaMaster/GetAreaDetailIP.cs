using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.AreaMaster
{
    [DataContract]
    public class GetAreaDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string areaImagePath { get; set; }

        public GetAreaDetailIP()
        {
            pkId = string.Empty;
            applicationPath = string.Empty;
            areaImagePath = string.Empty;
        }
    }
}
