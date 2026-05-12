using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityConditionMaster
{
    [DataContract]
    public class PutAbnormalityConditionEditIP : InputDto
    {
        [DataMember]
        public TB_M_ABNORMAL_CONDITION abnormalityConditionMaster { get; set; }

        public PutAbnormalityConditionEditIP()
        {
            abnormalityConditionMaster = new TB_M_ABNORMAL_CONDITION();
        }
    }
}
