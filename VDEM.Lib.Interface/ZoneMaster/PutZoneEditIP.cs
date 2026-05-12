using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ZoneMaster
{
    [DataContract]
    public class PutZoneEditIP : InputDto
    {
        [DataMember]
        public TB_M_ZONE_MASTER zoneMaster { get; set; }

        [DataMember]
        public TB_M_APP_SETTINGS appMaster { get; set; }

        public PutZoneEditIP()
        {
            zoneMaster = new TB_M_ZONE_MASTER();
            appMaster= new TB_M_APP_SETTINGS();
        }
    }
}
