using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityGroupMaster
{
    [DataContract]
    public class PutAbnormalityGroupEditIP : InputDto
    {
        [DataMember]
        public TB_M_ABNORMAL_GROUP abnormalityGroupMaster { get; set; }

        public PutAbnormalityGroupEditIP()
        {
            abnormalityGroupMaster = new TB_M_ABNORMAL_GROUP();
        }
    }
}
