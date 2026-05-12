using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.BrandNameMaster
{
    [DataContract]
    public class GetBrandNameDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_BRAND_NAME brandNameMaster { get; set; }
        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster{ get; set; }

        public GetBrandNameDetailOP()
        {
            brandNameMaster = new TB_M_BRAND_NAME();
            modelMaster = new List<TB_M_MODEL_MASTER>();
        }
    }
}
