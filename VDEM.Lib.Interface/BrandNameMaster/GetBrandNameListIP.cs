using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.BrandNameMaster
{
    [DataContract]
    public class GetBrandNameListIP : InputDto
    {
        [DataMember]
        public string plantPKId { get; set; }
        [DataMember]
        public string modelPkId { get; set; }
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


        public GetBrandNameListIP()
        {
            plantPKId = string.Empty;
            modelPkId = string.Empty;
            isActive = string.Empty;
            plantName = string.Empty;

        }
    }
}
