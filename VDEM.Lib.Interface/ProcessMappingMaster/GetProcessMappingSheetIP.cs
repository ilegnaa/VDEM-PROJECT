using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class GetProcessMappingSheetIP : InputDto
    {

        [DataMember]
        public string deptId { get; set; }
        [DataMember]
        public string divisionId { get; set; }
        [DataMember]
        public string lineId { get; set; }
        [DataMember]
        public string groupId { get; set; }
        [DataMember]
        public string plantId { get; set; }
        public GetProcessMappingSheetIP()
        {
            deptId = string.Empty;
            divisionId = string.Empty;
            groupId = string.Empty;
            lineId = string.Empty;
            plantId = string.Empty;
        }
    }
}
