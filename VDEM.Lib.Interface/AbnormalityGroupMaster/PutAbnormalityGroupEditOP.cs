using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityGroupMaster
{
    [DataContract]
    public class PutAbnormalityGroupEditOP : OutputDto
    {
        [DataMember]
        public TB_M_ABNORMAL_GROUP abnormalityGroupMaster { get; set; }

        public PutAbnormalityGroupEditOP()
        {
            abnormalityGroupMaster = new TB_M_ABNORMAL_GROUP();
        }
    }
}
