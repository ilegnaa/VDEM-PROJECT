using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.EngineTypeMaster
{
    [DataContract]
    public class GetEngineTypeDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetEngineTypeDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
