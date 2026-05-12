using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DivisionMaster
{
    [DataContract]
    public class GetDivisionListIP : InputDto
    {   
        [DataMember]
        public string division { get; set; }
        [DataMember]
        public string plantName { get; set; }
        [DataMember]
        public string activeStatus { get; set; }
        public GetDivisionListIP()
        {
            division = string.Empty;
            plantName = string.Empty;
            activeStatus = string.Empty;
        }
    }
}
