using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DestinationMaster
{
    [DataContract]
    public class GetDestinationListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string plantName { get; set; }


        public GetDestinationListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
