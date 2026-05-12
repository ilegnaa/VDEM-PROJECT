using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.KatashikiMaster
{
    [DataContract]
    public class GetKatashikiDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetKatashikiDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
