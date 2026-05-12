using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SystemMaster
{
    [DataContract]
    public class GetSystemDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetSystemDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
