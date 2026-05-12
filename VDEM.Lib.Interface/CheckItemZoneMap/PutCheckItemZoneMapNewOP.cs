using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemZoneMap
{
    [DataContract]
    public class PutCheckItemZoneMapNewOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSP_CHECKITEM_PHOTOGRID> checkItemZone { get; set; }

        public PutCheckItemZoneMapNewOP()
        {
            checkItemZone = new List<TB_M_INSP_CHECKITEM_PHOTOGRID>();
        }
    }
}
