using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.GroupMaster
{
    [DataContract]
    public class GetGroupDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetGroupDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
