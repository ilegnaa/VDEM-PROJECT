using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecConditionMaster
{
    [DataContract]
    public class GetSpecConditionListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CONDITION> specConditionMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_CATAGORY_MASTER> defectCategoryMaster { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> abnormalConditionMaster { get; set; }
        [DataMember]
        public List<SpecCondImageInfo> SpecCondIm { get; set; } 

        

        public GetSpecConditionListOP()
        {
            specConditionMaster = new List<TB_M_SPEC_CONDITION>();
            defectCategoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            abnormalConditionMaster = new List<TB_M_ABNORMAL_CONDITION>();
            SpecCondIm = new List<SpecCondImageInfo>();

        }
    }
    public class SpecCondImageInfo
    {
        public int SpecId { get; set; }
        public string specConImage { get; set; }
    }
}
