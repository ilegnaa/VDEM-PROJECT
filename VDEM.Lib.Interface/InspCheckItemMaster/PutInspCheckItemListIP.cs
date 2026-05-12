using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspCheckItemMaster
{
    [DataContract]
    public class PutInspCheckItemListIP : InputDto
    {
        [DataMember]
        public List<TB_M_INSP_CHECKITEM> inspCheckItemMaster { get; set; }

        [DataMember]
        public List<TB_M_CHKITEM_GR_ABNORML_CON_MAP> checkItemAbnormalConMap { get; set; }

        [DataMember]
        public string photoFile { get; set; }

        [DataMember]
        public string applicationPath { get; set; }
        [DataMember]
        public string imageBulkUploadLocation { get; set; }

        [DataMember]
        public string checkItemImagePath { get; set; }

        public PutInspCheckItemListIP()
        {
            inspCheckItemMaster = new List<TB_M_INSP_CHECKITEM>();
            photoFile = string.Empty;
            applicationPath = string.Empty;
            checkItemImagePath = string.Empty;
            imageBulkUploadLocation = string.Empty;
        }
    }
}
