using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DestinationMaster
{
    [DataContract]
    public class GetDestinationDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetDestinationDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
