using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemCommunicationMappingListIP : InputDto
    {
        [DataMember]
        public string linePkId { get; set; }


        [DataMember]
        public string plantPkId { get; set; }

        [DataMember]
        public string divisionPkId { get; set; }

        [DataMember]
        public string departmentPkId { get; set; }


        [DataMember]
        public string processPkId { get; set; }


        [DataMember]
        public string specConditionPkId { get; set; }

        [DataMember]
        public string SpecItemPkId { get; set; }

        [DataMember]
        public string abnormalConditionPkId { get; set; }

        [DataMember]
        public string isActive { get; set; }
        [DataMember]
        public string isMapped { get; set; }

        [DataMember]
        public string ImagePath { get; set; }

        [DataMember]
        public string ImagePathPrefix { get; set; }

        [DataMember]
        public int pageSize { get; set; }

        [DataMember]
        public int pageIndex { get; set; }

        [DataMember]
        public string ToFolder { get; set; }

       
        public GetSpecCheckItemCommunicationMappingListIP()
        {
            linePkId = string.Empty;
            plantPkId = string.Empty;
            divisionPkId = string.Empty;
            departmentPkId = string.Empty;
            processPkId = string.Empty;
            specConditionPkId = string.Empty;
            SpecItemPkId = string.Empty;
            abnormalConditionPkId= string.Empty;
            isActive = string.Empty;
            isMapped = string.Empty;
            linePkId = string.Empty;
            ImagePath = string.Empty;
            ImagePathPrefix = string.Empty;
            pageSize = 0;
            pageIndex = 0;
            ToFolder= string.Empty;
            plantPkId = string.Empty;
        }
    }
}
