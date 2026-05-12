using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class PutCheckItemMappingNewOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CHECK_ITEM_SFX_PR_MAP> checkItemMapMaster { get; set; }

        public PutCheckItemMappingNewOP()
        {
            checkItemMapMaster = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
        }
    }
}
