using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.EmissionTypeMaster
{
    [DataContract]
    public class GetEmissionTypeListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string plantName { get; set; }


        public GetEmissionTypeListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
