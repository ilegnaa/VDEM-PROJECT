using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetCheckItemCommunicationMappingInfoIP : InputDto
    {
        [DataMember]
        public string CheckItemPkId { get; set; }

        [DataMember]
        public string abnormalGrpPkId { get; set; }
        [DataMember]
        public string abnormalCondPkId { get; set; }

        [DataMember]
        public string processPkId { get; set; }


        public GetCheckItemCommunicationMappingInfoIP()
        {
            CheckItemPkId = string.Empty;
            abnormalGrpPkId = string.Empty; 
            abnormalCondPkId = string.Empty;
            processPkId = string.Empty;
          
        }
    }
}
