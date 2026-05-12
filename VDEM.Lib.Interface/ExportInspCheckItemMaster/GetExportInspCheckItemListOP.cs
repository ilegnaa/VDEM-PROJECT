using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ExportInspCheckItemMaster
{
    [DataContract]
    public class GetExportInspCheckItemListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSP_CHECKITEM> inspCheckItemMaster { get; set; }

        [DataMember]
        public List<CheckGroupPresnt> isGroupPresent { get; set; }

        [DataMember]
        public int RowCount { get; set; }

        [DataMember]
        public List<string> checkItems { get; set; }

        public GetExportInspCheckItemListOP()
        {
            inspCheckItemMaster = new List<TB_M_INSP_CHECKITEM>();
            isGroupPresent = new List<CheckGroupPresnt>();
            RowCount = 0;
            checkItems = new List<string>();
        }
    }

    public class CheckGroupPresnt
    {
        public decimal pkId { get; set; }
   
        public bool isPresent { get; set; }

        public CheckGroupPresnt()
        {
            isPresent = false;
            pkId = 0;
        }
    }
}
