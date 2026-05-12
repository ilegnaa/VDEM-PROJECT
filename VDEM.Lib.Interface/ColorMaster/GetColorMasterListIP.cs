using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ColorMaster
{
    [DataContract]
    public class GetColorMasterListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }
        public GetColorMasterListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
