using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition
{
    [DataContract]
    public class GetCheckItemGroupAndAbnormalConDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> checkItemGrpAbnormal { get; set; }

        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> checkItemGrpAllAbnormal { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> abnormalConMaster { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_GROUP> abnormalGroupMaster { get; set; }

        [DataMember]
        public List<TB_M_UOM_MASTER> uomMaster { get; set; }

        public GetCheckItemGroupAndAbnormalConDetailOP()
        {
            checkItemGrpAbnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            checkItemGrpAllAbnormal = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            abnormalConMaster = new List<TB_M_ABNORMAL_CONDITION>();
            abnormalGroupMaster = new List<TB_M_ABNORMAL_GROUP>();
            uomMaster = new List<TB_M_UOM_MASTER>();
        }
    }
}
