using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.InspectionMethodMaster
{
    [DataContract]
    public class GetInspectionMethodListIP : InputDto
    {
        [DataMember]
        public string inspMethodPkId { get; set; }

        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }




        public GetInspectionMethodListIP()
        {
            inspMethodPkId = string.Empty;
            isActive = string.Empty;
            plantName = string.Empty;
            
        }
    }
}
