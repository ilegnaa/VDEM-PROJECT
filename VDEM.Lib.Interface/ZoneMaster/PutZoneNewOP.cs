using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ZoneMaster
{
    [DataContract]
    public class PutZoneNewOP : OutputDto
    {
        [DataMember]
        public TB_M_ZONE_MASTER zoneMaster { get; set; }

        public PutZoneNewOP()
        {
            zoneMaster = new TB_M_ZONE_MASTER();
        }
    }
}
