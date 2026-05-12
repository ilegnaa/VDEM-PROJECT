using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class GetModelColorDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetModelColorDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
