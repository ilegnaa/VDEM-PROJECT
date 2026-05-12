using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.PlantMaster
{
    [DataContract]
    public class GetPlantDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetPlantDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
