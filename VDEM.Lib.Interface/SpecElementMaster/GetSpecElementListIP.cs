using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecElementMaster
{
    [DataContract]
    public class GetSpecElementListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


        [DataMember]
        public string division { get; set; }

        [DataMember]
        public string specElementName { get; set; }


        public GetSpecElementListIP()
        {
            isActive = string.Empty;
            specElementName = string.Empty;
            plantName = string.Empty;
            division = string.Empty;
        }
    }
}
