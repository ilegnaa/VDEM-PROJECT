using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ZoneMaster
{
    [DataContract]
    public class PutZoneNewIP : InputDto
    {
        [DataMember]
        public TB_M_ZONE_MASTER zoneMaster { get; set; }

        public PutZoneNewIP()
        {
            zoneMaster = new TB_M_ZONE_MASTER();
        }
    }
}
