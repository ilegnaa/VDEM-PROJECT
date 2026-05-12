using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemGroupAndAbnormalCondition
{
    [DataContract]
    public class PutCheckItemGroupAndAbnormalConNewOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> checkItemAbnormalConMap { get; set; }


        public PutCheckItemGroupAndAbnormalConNewOP()
        {
            checkItemAbnormalConMap = new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
        }
    }
}
