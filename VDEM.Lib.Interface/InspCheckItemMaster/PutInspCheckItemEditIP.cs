using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspCheckItemMaster
{
    [DataContract]
    public class PutInspCheckItemEditIP : InputDto
    {
        [DataMember]
        public TB_M_INSP_CHECKITEM inspCheckItemMaster { get; set; }

        [DataMember]
        public string photoFile { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string checkItemImagePath { get; set; }

        public PutInspCheckItemEditIP()
        {
            inspCheckItemMaster = new TB_M_INSP_CHECKITEM();
            photoFile = string.Empty;
            applicationPath = string.Empty;
            checkItemImagePath = string.Empty;
        }
    }
}
