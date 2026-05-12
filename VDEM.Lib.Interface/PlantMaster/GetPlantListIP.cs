using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.PlantMaster
{
    [DataContract]
    public class GetPlantListIP : InputDto
    {
        [DataMember]
        public string companyPkId { get; set; }

        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string plantPkId { get; set; }
        
        public GetPlantListIP()
        {
            companyPkId = string.Empty;
            isActive = string.Empty;
            plantPkId = string.Empty;
        }
    }
}
