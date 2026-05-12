using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        [DataMember]
        public List<TB_M_COLOR_MASTER> colorMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> suffixMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> respMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> rankMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_CATAGORY_MASTER> categoryMaster { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> abnormalMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        public GetIQPRMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            colorMaster = new List<TB_M_COLOR_MASTER>();
            suffixMaster = new List<TB_M_MANUAL_SFX_MAP>();
            respMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            rankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            categoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            abnormalMaster = new List<TB_M_ABNORMAL_CONDITION>();
        }
    }
}
