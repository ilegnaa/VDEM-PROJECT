using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class GetProcessMappingListIP : InputDto
    {
        [DataMember]
        public string processPKId { get; set; }

        [DataMember]
        public string plantPKId { get; set; }
        [DataMember]
        public string divisionPKId { get; set; }
        [DataMember]
        public string deptPKId { get; set; }

       

        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string linePkId { get; set; }

        [DataMember]
        public int pageSize { get; set; }

        [DataMember]
        public int pageIndex { get; set; }

        public GetProcessMappingListIP()
        {
            processPKId = string.Empty;
            isActive = string.Empty;
            plantPKId = string.Empty;
            deptPKId = string.Empty;
            divisionPKId = string.Empty;
            linePkId = string.Empty;
            pageSize = 0;
            pageIndex = 0;
        }
    }
}
