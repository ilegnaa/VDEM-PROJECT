using System.Runtime.Serialization;
using System.Collections.Generic;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemZoneMap
{
    [DataContract]
    public class PutCheckItemZoneMapNewIP : InputDto
    {
        [DataMember]
        public List<TB_M_INSP_CHECKITEM_PHOTOGRID> checkItemZone { get; set; }

        public PutCheckItemZoneMapNewIP()
        {
            checkItemZone = new List<TB_M_INSP_CHECKITEM_PHOTOGRID>();
        }
    }
}
