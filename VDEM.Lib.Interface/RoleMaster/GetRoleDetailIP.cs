using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.RoleMaster
{
    [DataContract]
    public class GetRoleDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetRoleDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
