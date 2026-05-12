using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspCheckItemMaster
{
    [DataContract]
    public class PutInspCheckItemListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSP_CHECKITEM> inspCheckItemMaster { get; set; }

        public PutInspCheckItemListOP()
        {
            inspCheckItemMaster = new List<TB_M_INSP_CHECKITEM>();
        }
    }
}
