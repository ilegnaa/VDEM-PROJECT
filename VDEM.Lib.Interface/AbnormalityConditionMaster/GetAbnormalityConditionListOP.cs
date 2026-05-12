using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityConditionMaster
{
    [DataContract]
    public class GetAbnormalityConditionListOP : OutputDto
    {
        [DataMember]
        public List<ABNORMAL_CONDITION> abnormalityConditionMaster { get; set; }

        public GetAbnormalityConditionListOP()
        {
            abnormalityConditionMaster = new List<ABNORMAL_CONDITION>();
        }
    }

    public class ABNORMAL_CONDITION
    {
        public decimal PK_ID { get; set; }
        public decimal PK_ID_GROUP { get; set; }
        public string PK_ID_GROUP_NAME { get; set; }
        public string ABNORMAL_CONDITION_CD { get; set; }
        public string ABNORMAL_CONDITION_NAME { get; set; }
        public bool IS_ACTIVE { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public string UPDATE_BY { get; set; }
        public DateTime UPDATE_DATE { get; set; }
    }
}
