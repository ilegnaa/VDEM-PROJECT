using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.LineMaster
{
    [DataContract]
    public class GetLineDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetLineDetailIP()
        {
            pkId = string.Empty;
        }
    }
}