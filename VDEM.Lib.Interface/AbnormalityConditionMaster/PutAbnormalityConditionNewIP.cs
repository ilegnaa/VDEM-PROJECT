using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityConditionMaster
{
    [DataContract]
    public class PutAbnormalityConditionNewIP : InputDto
    {
        [DataMember]
        public TB_M_ABNORMAL_CONDITION abnormalityConditionMaster { get; set; }

        public PutAbnormalityConditionNewIP()
        {
            abnormalityConditionMaster = new TB_M_ABNORMAL_CONDITION();
        }
    }
}
