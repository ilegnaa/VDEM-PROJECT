using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemZoneMap
{
    [DataContract]
    public class GetCheckItemZoneMapDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSP_CHECKITEM_PHOTOGRID> checkItemZones { get; set; }

        public GetCheckItemZoneMapDetailOP()
        {
            checkItemZones = new List<TB_M_INSP_CHECKITEM_PHOTOGRID>();
        }
    }
}
