using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.UserMaster
{
    [DataContract]
    public class GetUserDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetUserDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
