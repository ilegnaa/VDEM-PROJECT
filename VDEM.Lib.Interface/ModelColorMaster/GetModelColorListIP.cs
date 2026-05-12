using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class GetModelColorListIP : InputDto
    {
        [DataMember]
        public string plantPKId { get; set; }

        [DataMember]
        public string modelPkId { get; set; }

        [DataMember]
        public string modelName { get; set; }

        [DataMember]
        public string katashikiPkId { get; set; }

        [DataMember]
        public string suffixPkId { get; set; }

        [DataMember]
        public string colorCode { get; set; }

        [DataMember]
        public string isActive { get; set; }

        public GetModelColorListIP()
        {
            plantPKId = string.Empty;
            modelPkId = string.Empty;
            modelName = string.Empty;
            katashikiPkId = string.Empty;
            suffixPkId = string.Empty;
            colorCode = string.Empty;
            isActive = string.Empty;
        }
    }
}
