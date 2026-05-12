using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.TransmissionTypeMaster
{
    [DataContract]
    public class GetTransmissionTypeListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


        public GetTransmissionTypeListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
