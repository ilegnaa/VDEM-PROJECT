using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.GroupMaster
{
    [DataContract]
    public class GetGroupListIP : InputDto
    {   
        [DataMember]
        public string division { get; set; }
        [DataMember]
        public string plantName { get; set; }
        [DataMember]
        public string department { get; set; }
        [DataMember]
        public string lineName { get; set; }
        [DataMember]
        public string groupName { get; set; }
        [DataMember]
        public string activeStatus { get; set; }
        public GetGroupListIP()
        {
            division = string.Empty;
            plantName = string.Empty;
            department = string.Empty;
            lineName = string.Empty;
            groupName = string.Empty;
            activeStatus = string.Empty;
        }
    }
}
