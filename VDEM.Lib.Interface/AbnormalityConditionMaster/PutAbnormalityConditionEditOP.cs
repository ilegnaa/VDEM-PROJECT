using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityConditionMaster
{
    [DataContract]
    public class PutAbnormalityConditionEditOP : OutputDto
    {
        [DataMember]
        public TB_M_ABNORMAL_CONDITION abnormalityConditionMaster { get; set; }

        public PutAbnormalityConditionEditOP()
        {
            abnormalityConditionMaster = new TB_M_ABNORMAL_CONDITION();
        }
    }
}
