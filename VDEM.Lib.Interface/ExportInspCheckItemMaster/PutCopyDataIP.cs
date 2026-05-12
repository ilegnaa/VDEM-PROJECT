using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ExportInspCheckItemMaster
{
    [DataContract]
    public class PutCopyDataIP : InputDto
    {
        [DataMember]
        public List<TB_M_INSP_CHECKITEM> inspCheckItemMaster { get; set; }
        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> checkItemConMap { get; set; }

        [DataMember]
        public string inspectionLinePkId { get; set; }

        [DataMember]
        public string modelPkId { get; set; }

        [DataMember]
        public string Searchmodel { get; set; }
        [DataMember]
        public string Searchline { get; set; }

        [DataMember]
        public string DivisionPkid { get; set; }

        [DataMember]
        public string updateBy { get; set; }

        [DataMember]
        public List<int> Pkids { get; set; }
        [DataMember]
        public List<string> CheckItems { get; set; }
        [DataMember]
        public List<string> Areamain { get; set; }
        [DataMember]
        public List<string> Veharea { get; set; }
        [DataMember]
        public bool CopyPhoto { get; set; }
        [DataMember]
        public string Plantcode { get; set; }
        public PutCopyDataIP()
        {
            inspCheckItemMaster = new List<TB_M_INSP_CHECKITEM>();
            checkItemConMap=new List<TB_M_CHKITEM_GR_ABNORML_CON_MAP>();
            inspectionLinePkId = string.Empty;
            modelPkId = string.Empty;
            DivisionPkid = string.Empty;
            updateBy = string.Empty;
            CopyPhoto = false;
            Searchmodel= string.Empty;
            Plantcode= string.Empty;
        }
    }
}
