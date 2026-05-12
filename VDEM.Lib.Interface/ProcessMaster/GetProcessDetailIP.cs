using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ProcessMaster
{
    [DataContract]
    public class GetProcessDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetProcessDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
