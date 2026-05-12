using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemListBasedOnConOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CHECK_ITEM_SFX_PR_MAP> checkItemMapMaster { get; set; }

        [DataMember]
        public List<TB_M_INSP_CHECKITEM> checkItemList { get; set; }

        [DataMember]
        public TB_M_CHECK_ITEM_SFX_PR_MAP checkItem { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_AB_COND_MAP> allMappedData { get; set; }

        [DataMember]
        public bool isProblemMapped { get; set; }

        [DataMember]
        public bool isProblemMappedNotVhms { get; set; }

        public GetCheckItemListBasedOnConOP()
        {
            checkItemMapMaster = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            checkItemList = new List<TB_M_INSP_CHECKITEM>();
            checkItem= new TB_M_CHECK_ITEM_SFX_PR_MAP();
            isProblemMapped = false;
            isProblemMappedNotVhms = false;
            allMappedData= new List<TB_M_PROCESS_AB_COND_MAP>();
        }
    }
}
