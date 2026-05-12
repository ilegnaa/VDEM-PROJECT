using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ModelMaster
{
    [DataContract]
    public class GetModelDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetModelDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
