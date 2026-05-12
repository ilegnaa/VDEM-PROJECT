using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class PutCheckItemCommunicationMappingEditIP : InputDto
    {
        [DataMember]
        public List<TB_M_PROCESS_AB_COND_MAP> checkItemCommunicationMapMaster { get; set; }

        [DataMember]
        public List<DelObject> delValues { get; set; }

        [DataMember]
        public string plantName { get; set; }

        [DataMember]
        public List<string> pkIds { get; set; }

        public PutCheckItemCommunicationMappingEditIP()
        {
            checkItemCommunicationMapMaster = new List<TB_M_PROCESS_AB_COND_MAP>();
            delValues = new List<DelObject>();
            plantName = string.Empty;
            pkIds = new List<string>(); 
        }
    }

    [DataContract]
    public class DelObject
    {
        [DataMember]
        public string CheckItemPkid { get; set; }

        [DataMember]
        public string AbnormalConditionPkid { get; set; }

        [DataMember]
        public string AbnormalGroupPkid { get; set; }

        public DelObject()
        {
            CheckItemPkid = string.Empty;
            AbnormalGroupPkid = string.Empty;
            AbnormalConditionPkid = string.Empty;
        }
    }
}
