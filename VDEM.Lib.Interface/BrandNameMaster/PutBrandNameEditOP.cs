using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.BrandNameMaster
{
    [DataContract]
    public class PutBrandNameEditOP : OutputDto
    {
        [DataMember]
        public TB_M_BRAND_NAME brandNameMaster { get; set; }

        public PutBrandNameEditOP()
        {
            brandNameMaster = new TB_M_BRAND_NAME();
        }
    }
}
