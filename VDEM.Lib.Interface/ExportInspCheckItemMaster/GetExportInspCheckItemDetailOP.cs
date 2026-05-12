using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ExportInspCheckItemMaster
{
    [DataContract]
    public class GetExportInspCheckItemDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_INSP_CHECKITEM inspCheckItemMaster { get; set; }

        [DataMember]
        public string checkItemImage { get; set; }

        [DataMember]
        public bool isMapped { get; set; }

        public GetExportInspCheckItemDetailOP()
        {
            inspCheckItemMaster = new TB_M_INSP_CHECKITEM();
            checkItemImage = string.Empty;
            isMapped = true;
        }
    }
}
