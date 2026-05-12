using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ReasonMaster
{
    [DataContract]
    public class GetReasonListIP : InputDto
    {
        [DataMember]
        public string respPkId { get; set; }
        [DataMember]
        public string plantName { get; set; }

        [DataMember]
        public string division { get; set; }

        [DataMember]
        public string isActive { get; set; }
        
        public GetReasonListIP()
        {
            respPkId = string.Empty;
            plantName = string.Empty;
            division = string.Empty;
            isActive = string.Empty;
        }
    }
}
