using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspCheckItemMaster
{
    [DataContract]
    public class PutInspCheckItemNewOP : OutputDto
    {
        [DataMember]
        public TB_M_INSP_CHECKITEM inspCheckItemMaster { get; set; }

        public PutInspCheckItemNewOP()
        {
            inspCheckItemMaster = new TB_M_INSP_CHECKITEM();
        }
    }
}
