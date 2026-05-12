using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.InspectionFrequencyMaster
{
    [DataContract]
    public class GetInspectionFreqListIP : InputDto
    {
        [DataMember]
        public string inspectionFreqPkId { get; set; }

        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }




        public GetInspectionFreqListIP()
        {
            inspectionFreqPkId = string.Empty;
            isActive = string.Empty;
            plantName = string.Empty;
          
        }
    }
}
