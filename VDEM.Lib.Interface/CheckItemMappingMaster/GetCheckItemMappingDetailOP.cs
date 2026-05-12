using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemMappingDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CHECK_ITEM_SFX_PR_MAP> checkItemMapMaster { get; set; }

        [DataMember]
        public List<TB_M_INSP_CHECKITEM> checkItemList { get; set; }

        [DataMember]
        public List<TB_M_AREA_MASTER> areaMaster { get; set; }

        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> katashikiMaster { get; set; }

        [DataMember]
        public string areaPkID { get; set; }

        [DataMember]
        public string lineName { get; set; }

        [DataMember]
        public string modelName { get; set; }

        [DataMember]
        public string linePkID { get; set; }

        [DataMember]
        public string plantName { get; set; }

        public GetCheckItemMappingDetailOP()
        {
            checkItemMapMaster = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            checkItemList = new List<TB_M_INSP_CHECKITEM>();
            areaMaster = new List<TB_M_AREA_MASTER>();
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
            areaPkID = string.Empty;
            lineName = string.Empty;
            modelName = string.Empty;
            linePkID = string.Empty;
            plantName = string.Empty;
        }
    }
}
