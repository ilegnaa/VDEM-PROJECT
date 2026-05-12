using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class GetProcessMappingDeleteIP : InputDto
    {
        [DataMember]
        public List<string> pkIds { get; set; }

        [DataMember]
        public string UserId { get; set; }

        public GetProcessMappingDeleteIP()
        {
            pkIds = new List<string>();
        }
    }
}
