using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.TransmissionTypeMaster
{
    [DataContract]
    public class GetTransmissionTypeDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetTransmissionTypeDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
