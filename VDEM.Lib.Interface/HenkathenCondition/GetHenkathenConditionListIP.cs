using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.HenkathenConditionMaster
{
    [DataContract]
    public class GetHenkathenConditionListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string henkatenCategory { get; set; }

        [DataMember]
        public string plantName { get; set; }

        public GetHenkathenConditionListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;
            henkatenCategory = string.Empty;
        }
    }
}
