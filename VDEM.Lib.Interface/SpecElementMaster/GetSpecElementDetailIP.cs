using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecElementMaster
{
    [DataContract]
    public class GetSpecElementDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetSpecElementDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
