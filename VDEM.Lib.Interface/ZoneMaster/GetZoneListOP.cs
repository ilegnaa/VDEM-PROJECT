using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ZoneMaster
{
    [DataContract]
    public class GetZoneListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_ZONE_MASTER> zoneMaster { get; set; }

        public GetZoneListOP()
        {
            zoneMaster = new List<TB_M_ZONE_MASTER>();
        }
    }
}
