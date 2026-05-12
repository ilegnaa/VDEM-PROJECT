using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.AppSettings
{
    [DataContract]
    public class GetAppSettingsIP : InputDto
    {

        [DataMember]
        public string plantName { get; set; }


        public GetAppSettingsIP()
        {
            plantName = string.Empty;
        }
    }
}
