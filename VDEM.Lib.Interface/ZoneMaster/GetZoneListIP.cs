using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ZoneMaster
{
    [DataContract]
    public class GetZoneListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }




        public GetZoneListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;
            
        }
    }
}
