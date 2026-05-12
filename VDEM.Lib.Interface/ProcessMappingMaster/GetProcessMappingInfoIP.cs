using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMappingMaster
{
    [DataContract]
    public class GetProcessMappingInfoIP : InputDto
    {


        [DataMember]
        public string GroupPkId { get; set; }

        [DataMember]
        public string lineID { get; set; }

        [DataMember]
        public string linePkId { get; set; }

        public GetProcessMappingInfoIP()
        {

            GroupPkId = string.Empty;
            lineID = string.Empty;
            linePkId = string.Empty;
        }
    }
}
