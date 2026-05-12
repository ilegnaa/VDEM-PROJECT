using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition
{
    [DataContract]
    public class PutCheckItemGroupAndAbnormalConEditIP : InputDto
    {
        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> checkItemAbnormalConMap { get; set; }
        [DataMember]
        public bool isRemove { get; set; }
        public PutCheckItemGroupAndAbnormalConEditIP()
        {
            checkItemAbnormalConMap = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            isRemove = false;
        }
    }
}
