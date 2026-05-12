using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ZoneMaster
{
    [DataContract]
    public class GetZoneDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_ZONE_MASTER zoneMaster { get; set; }

        [DataMember]
        public TB_M_APP_SETTINGS appMaster { get; set; }

        [DataMember]
        public string Url { get;set; }

        public GetZoneDetailOP()
        {
            zoneMaster = new TB_M_ZONE_MASTER();
            appMaster = new TB_M_APP_SETTINGS();
            Url = string.Empty;
        }
    }
}
