using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.BrandNameMaster
{
    [DataContract]
    public class PutBrandNameNewIP : InputDto
    {
        [DataMember]
        public TB_M_BRAND_NAME brandNameMaster { get; set; }

        public PutBrandNameNewIP()
        {
            brandNameMaster = new TB_M_BRAND_NAME();
        }
    }
}
