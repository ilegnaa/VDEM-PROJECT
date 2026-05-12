using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.LineMaster
{
    [DataContract]
    public class GetLineListIP : InputDto
    {
        [DataMember]
        public string division { get; set; }
        [DataMember]
        public string plantName { get; set; }
        [DataMember]
        public string department { get; set; }
        [DataMember]
        public string lineSection { get; set; }
        [DataMember]
        public string activeStatus { get; set; }
        [DataMember]
        public int lineId { get; set; }
        public GetLineListIP()
        {
            division = string.Empty;
            plantName = string.Empty;
            department = string.Empty;
            lineSection = string.Empty;
            activeStatus = string.Empty;
            lineId = 0;
        }
    }
}