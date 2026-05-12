using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.BrandNameMaster
{
    [DataContract]
    public class PutBrandNameEditIP : InputDto
    {
        [DataMember]
        public TB_M_BRAND_NAME  brandNameMaster { get; set; }

        public PutBrandNameEditIP()
        {
            brandNameMaster = new TB_M_BRAND_NAME();
        }
    }
}
