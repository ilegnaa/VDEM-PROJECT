using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class PutCheckItemMappingNewIP : InputDto
    {
        [DataMember]
        public List<TB_M_CHECK_ITEM_SFX_PR_MAP> checkItemMapMaster { get; set; }

        [DataMember]
        public decimal? PK_ID_SCHEDULE { get; set; }

        [DataMember]
        public string CheckItemIDs { get; set; }

        [DataMember]
        public string PlantCode { get; set; }

        [DataMember]
        public bool IS_COPYDATA {  get; set; }
        public PutCheckItemMappingNewIP()
        {
            checkItemMapMaster = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            PK_ID_SCHEDULE = null;
            IS_COPYDATA = false;
            PlantCode = string.Empty;
        }
    }
}
