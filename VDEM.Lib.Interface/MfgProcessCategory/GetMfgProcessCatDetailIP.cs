using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.MfgProcessCategory
{
    [DataContract]
    public class GetMfgProcessCatDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetMfgProcessCatDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
