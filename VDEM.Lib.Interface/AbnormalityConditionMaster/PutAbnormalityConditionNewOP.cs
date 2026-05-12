using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityConditionMaster
{
    [DataContract]
    public class PutAbnormalityConditionNewOP : OutputDto
    {
        [DataMember]
        public TB_M_ABNORMAL_CONDITION abnormalityConditionMaster { get; set; }

        public PutAbnormalityConditionNewOP()
        {
            abnormalityConditionMaster = new TB_M_ABNORMAL_CONDITION();
        }
    }
}
