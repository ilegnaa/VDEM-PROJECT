using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspCheckItemMaster
{
    [DataContract]
    public class GetInspCheckItemDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_INSP_CHECKITEM inspCheckItemMaster { get; set; }

        [DataMember]
        public string checkItemImage { get; set; }

        [DataMember]
        public bool isMapped { get; set; }

        public GetInspCheckItemDetailOP()
        {
            inspCheckItemMaster = new TB_M_INSP_CHECKITEM();
            checkItemImage = string.Empty;
            isMapped = true;
        }
    }
}
