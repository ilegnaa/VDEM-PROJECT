using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AppSettings
{
    [DataContract]
    public class PutAppSettingsEditOP : OutputDto
    {
        [DataMember]
        public TB_M_APP_SETTINGS appSettingsMaster { get; set; }

        public PutAppSettingsEditOP()
        {
            appSettingsMaster = new TB_M_APP_SETTINGS();
        }
    }
}
