using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.MfgProcessCategory
{
    [DataContract]
    public class GetMfgProcessCatListIP : InputDto
    {
        [DataMember]
        public string mfgProcessCatPkId { get; set; }

        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }


        [DataMember]
        public string division { get; set; }

        [DataMember]
        public string plantPkId { get; set; }

        [DataMember]
        public string divisionPkId { get; set; }


        public GetMfgProcessCatListIP()
        {
            plantPkId = string.Empty;
            divisionPkId = string.Empty;
            mfgProcessCatPkId = string.Empty;
            isActive = string.Empty;
            plantName = string.Empty;
            division = string.Empty;
        }
    }
}
