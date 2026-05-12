using System.Runtime.Serialization;
using System.Collections.Generic;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition
{
    [DataContract]
    public class PutCheckItemGroupAndAbnormalConNewIP : InputDto
    {
        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> checkItemAbnormalConMap { get; set; }

        [DataMember]
        public bool isRemove { get; set; }

        public PutCheckItemGroupAndAbnormalConNewIP()
        {
            checkItemAbnormalConMap = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            isRemove = false;
        }
    }
}
