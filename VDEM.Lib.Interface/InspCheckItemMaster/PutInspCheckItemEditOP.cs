using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspCheckItemMaster
{
    [DataContract]
    public class PutInspCheckItemEditOP : OutputDto
    {
        [DataMember]
        public TB_M_INSP_CHECKITEM inspCheckItemMaster { get; set; }

        public PutInspCheckItemEditOP()
        {
            inspCheckItemMaster = new TB_M_INSP_CHECKITEM();
        }
    }
}
