using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecCheckItemFamily
{
    [DataContract]
    public class GetSpecCheckItemFamilyDetailIP : InputDto
    {
        [DataMember]
        public string pkid { get; set; }

        public GetSpecCheckItemFamilyDetailIP()
        {
            pkid = string.Empty;  
        }
    }
}
