using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AppSettings
{
    [DataContract]
    public class PutAppSettingsEditIP : InputDto
    {
        [DataMember]
        public TB_M_APP_SETTINGS appSettingsMaster { get; set; }

        public PutAppSettingsEditIP()
        {
            appSettingsMaster = new TB_M_APP_SETTINGS();
        }
    }
}