using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.EngineTypeMaster
{
    [DataContract]
    public class GetEngineTypeListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string plantName { get; set; }

        public GetEngineTypeListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;
        }
    }
}
