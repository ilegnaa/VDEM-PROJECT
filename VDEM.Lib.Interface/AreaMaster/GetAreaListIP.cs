using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.AreaMaster
{
    [DataContract]
    public class GetAreaListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string areaMainPkId { get; set; }

        [DataMember]
        public string areaName { get; set; }


        [DataMember]
        public string plantName { get; set; }


        [DataMember]
        public string division { get; set; }

        public GetAreaListIP()
        {
            isActive = string.Empty;
            areaMainPkId = string.Empty;
            areaName = string.Empty;
            plantName = string.Empty;
            division = string.Empty;
        }
    }
}
