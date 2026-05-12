using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class PutCheckItemMappingEditOP : OutputDto
    {
        [DataMember]
        public TB_M_CHECK_ITEM_SFX_PR_MAP checkItemMapMaster { get; set; }

        [DataMember]
        public List<SuffixColorList> returnList { get; set; }

        public PutCheckItemMappingEditOP()
        {
            checkItemMapMaster = new TB_M_CHECK_ITEM_SFX_PR_MAP();
            returnList = new List<SuffixColorList>();
        }
    }

    public class SuffixColorList
    {
        public string suffix { get; set; }

        public string color { get; set; }

        public string manual { get; set; }

        public string process { get; set; }

        public string area { get; set; }

        public string checkitem { get; set; }

        public SuffixColorList()
        {
            suffix = string.Empty;
            color = string.Empty;
            manual = string.Empty;
            process = string.Empty;
            area = string.Empty;
            checkitem = string.Empty;
        }
    }
}
