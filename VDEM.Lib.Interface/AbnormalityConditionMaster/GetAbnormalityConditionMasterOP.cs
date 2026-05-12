using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.AbnormalityConditionMaster
{
    [DataContract]
    public class GetAbnormalityConditionMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> abnormalityConditionMaster { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_GROUP> abnormalityGroupMaster { get; set; }


        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> defectRankMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> defectResponsibilityMaster { get; set; }

        [DataMember]
        public List<TB_M_INSPECTION_METHOD_MASTER> inspMethodMaster { get; set; }
/*
        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }*/

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetAbnormalityConditionMasterOP()
        {
            abnormalityConditionMaster = new List<TB_M_ABNORMAL_CONDITION>();
            abnormalityGroupMaster = new List<TB_M_ABNORMAL_GROUP>();
            defectRankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            defectResponsibilityMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            inspMethodMaster = new List<TB_M_INSPECTION_METHOD_MASTER>();
            //divisionMaster = new List<TB_M_DIVISION_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
