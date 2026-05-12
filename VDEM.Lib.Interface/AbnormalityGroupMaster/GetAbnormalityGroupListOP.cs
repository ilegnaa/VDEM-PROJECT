using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityGroupMaster
{
    [DataContract]
    public class GetAbnormalityGroupListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_ABNORMAL_GROUP> abnormalityGroupMaster { get; set; }

        public GetAbnormalityGroupListOP()
        {
            abnormalityGroupMaster = new List<TB_M_ABNORMAL_GROUP>();
        }
    }
}
