using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.BrandNameMaster
{
    [DataContract]
    public class GetBrandNameMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_BRAND_NAME> brandNameMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        public GetBrandNameMasterOP()
        {
            brandNameMaster = new List<TB_M_BRAND_NAME>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
        }
    }
}
