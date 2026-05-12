using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SystemMaster
{
    [DataContract]
    public class GetSystemListIP : InputDto
    {
        [DataMember]
        public string systemPkId { get; set; }

        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


        public GetSystemListIP()
        {
            systemPkId = string.Empty;
            isActive = string.Empty;
            plantName = string.Empty;
            
        }
    }
}
