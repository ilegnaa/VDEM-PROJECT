using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.LinePitchMaster
{
    [DataContract]
    public class GetLinePitchListIP : InputDto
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
        public string pitch { get; set; }
        [DataMember]
        public string activeStatus { get; set; }
        public GetLinePitchListIP()
        {
            division = string.Empty;
            plantName = string.Empty;
            department = string.Empty;
            lineSection = string.Empty;
            pitch = string.Empty;
            activeStatus = string.Empty;
        }
    }
}
