using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.DefinedHenkathenMaster
{
    [DataContract]
    public class GetDefinedHenkathenListIP : InputDto
    {

        [DataMember]
        public string plantName { get; set; }


        [DataMember]
        public string division { get; set; }

        [DataMember]
        public string henkathenCategoryId { get; set; }

        [DataMember]
        public string henkathenConditionId { get; set; }

        [DataMember]
        public string definedHenkathenName { get; set; }

        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string isMobileDisplay { get; set; }

        public GetDefinedHenkathenListIP()
        {
            plantName = string.Empty;
            division = string.Empty;
            henkathenCategoryId = string.Empty;
            henkathenConditionId = string.Empty;
            definedHenkathenName = string.Empty;
            isActive = string.Empty;
            isMobileDisplay = string.Empty;
        }
    }
}
