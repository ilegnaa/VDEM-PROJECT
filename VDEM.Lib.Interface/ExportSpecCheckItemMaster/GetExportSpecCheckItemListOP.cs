using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ExportSpecCheckItemMaster
{
    [DataContract]
    public class GetExportSpecCheckItemListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemMaster { get; set; }

        [DataMember]
        public List<CheckGroupPresnt> isGroupPresent { get; set; }

        [DataMember]
        public int RowCount { get; set; }

        public GetExportSpecCheckItemListOP()
        {
            specCheckItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            isGroupPresent = new List<CheckGroupPresnt>();
            RowCount = 0;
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
