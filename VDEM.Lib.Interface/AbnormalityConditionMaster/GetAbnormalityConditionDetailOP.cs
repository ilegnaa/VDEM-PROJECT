using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityConditionMaster
{
    [DataContract]
    public class GetAbnormalityConditionDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_ABNORMAL_CONDITION abnormalityConditionMaster { get; set; }

        public GetAbnormalityConditionDetailOP()
        {
            abnormalityConditionMaster = new TB_M_ABNORMAL_CONDITION();
        }
    }
}
