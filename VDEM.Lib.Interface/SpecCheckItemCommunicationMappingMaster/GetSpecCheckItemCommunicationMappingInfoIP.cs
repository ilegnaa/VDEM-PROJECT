using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemCommunicationMappingInfoIP : InputDto
    {
        [DataMember]
        public string specItemPkId { get; set; }

        [DataMember]
        public string processPkId { get; set; }
        [DataMember]

        public string specCondPkId { get; set; }

        public GetSpecCheckItemCommunicationMappingInfoIP()
        {
            specItemPkId = string.Empty;
            processPkId= string.Empty;
            specCondPkId = string.Empty;

        }
    }
}
