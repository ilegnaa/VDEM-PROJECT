using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.InspectionLocationMaster
{
    [DataContract]
    public class GetInspectionLocListIP : InputDto
    {
        [DataMember]
        public string inspectionLocPkId { get; set; }

        [DataMember]
        public string plantName { get; set; }

        [DataMember]
        public string division { get; set; }

        [DataMember]
        public string isActive { get; set; }

        
        public GetInspectionLocListIP()
        {
            inspectionLocPkId = string.Empty;
            isActive = string.Empty;
            plantName = string.Empty;
            division = string.Empty;    
        }
    }
}
