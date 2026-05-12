using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.AreaMainMaster
{
    [DataContract]
    public class GetAreaMainDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetAreaMainDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
