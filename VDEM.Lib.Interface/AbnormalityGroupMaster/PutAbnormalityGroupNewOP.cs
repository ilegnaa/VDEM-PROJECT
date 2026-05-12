using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityGroupMaster
{
    [DataContract]
    public class PutAbnormalityGroupNewOP : OutputDto
    {
        [DataMember]
        public TB_M_ABNORMAL_GROUP abnormalityGroupMaster { get; set; }

        public PutAbnormalityGroupNewOP()
        {
            abnormalityGroupMaster = new TB_M_ABNORMAL_GROUP();
        }
    }
}
