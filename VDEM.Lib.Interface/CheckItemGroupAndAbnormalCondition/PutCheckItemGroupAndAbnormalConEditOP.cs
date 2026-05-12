using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System.Collections.Generic;

namespace VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition
{
    [DataContract]
    public class PutCheckItemGroupAndAbnormalConEditOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> checkItemAbnormalConMap { get; set; }

        public PutCheckItemGroupAndAbnormalConEditOP()
        {
            checkItemAbnormalConMap = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
        }
    }
}
