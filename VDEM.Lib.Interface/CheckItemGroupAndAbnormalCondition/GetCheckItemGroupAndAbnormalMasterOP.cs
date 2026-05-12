using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition
{
    [DataContract]
    public class GetCheckItemGroupAndAbnormalMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> checkItemAbnormalConMap { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> abnormalConMaster { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_GROUP> abnormalGroupMaster { get; set; }

        [DataMember]
        public List<TB_M_UOM_MASTER> uomMaster { get; set; }

        public GetCheckItemGroupAndAbnormalMasterOP()
        {
            checkItemAbnormalConMap = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            abnormalConMaster = new List<TB_M_ABNORMAL_CONDITION>();
            abnormalGroupMaster = new List<TB_M_ABNORMAL_GROUP>();
            uomMaster = new List<TB_M_UOM_MASTER>();
        }
    }
}
