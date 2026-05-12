using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.HandleTypeMaster
{
    [DataContract]
    public class GetHandleTypeListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


        public GetHandleTypeListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
