using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.BrandNameMaster
{
    [DataContract]
    public class GetBrandNameDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetBrandNameDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
