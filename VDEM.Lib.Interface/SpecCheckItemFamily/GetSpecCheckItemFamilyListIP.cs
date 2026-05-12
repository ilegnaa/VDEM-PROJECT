using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecCheckItemFamily
{
    [DataContract]
    public class GetSpecCheckItemFamilyListIP : InputDto
    {
        [DataMember]
        public string plantpkid { get; set; }
        [DataMember]
        public string modelpkid { get; set; }
        [DataMember]
        public string familyName { get; set; }
        [DataMember]
        public string suffixpkid { get; set; }

        public GetSpecCheckItemFamilyListIP()
        {
            plantpkid = string.Empty;
            modelpkid = string.Empty;
            familyName = string.Empty;
            suffixpkid = string.Empty;
        }
    }
}
