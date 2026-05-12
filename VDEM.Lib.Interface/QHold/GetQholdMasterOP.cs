using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQholdMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }

        [DataMember]
        public List<TB_M_BRAND_NAME> brandMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> rankMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_CATAGORY_MASTER> categoryMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_COLOR> colorMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> respMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> katashikiMaster { get; set; }

        [DataMember]
        public List<TB_M_ENGINE_TYPE> engineMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> manualMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> tmpMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_PRIORITY_MASTER> defPriorityMaster { get; set; }

        [DataMember]
        public List<TB_M_ZONE_MASTER> zoneMaster { get; set; }

        [DataMember]
        public List<TB_M_AREA_MAIN> areaMainMaster { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> abnormalConditionMaster { get; set; }

        [DataMember]
        public List<TB_M_REASON_QHOLD> reasonQhold { get; set; }

        [DataMember]
        public List<TB_M_QHOLDLOG_VIN> qholdlogVin { get; set; }

        [DataMember]
        public List<TB_M_COLOR_MASTER> originalcolorMaster { get; set; }

        public GetQholdMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            brandMaster = new List<TB_M_BRAND_NAME>();
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
            rankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            categoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            colorMaster = new List<TB_M_MODEL_COLOR>();
            respMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
            engineMaster = new List<TB_M_ENGINE_TYPE>();
            manualMaster = new List<TB_M_MANUAL_SFX_MAP>();
            tmpMaster = new List<TB_M_MANUAL_SFX_MAP>();
            defPriorityMaster = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            zoneMaster = new List<TB_M_ZONE_MASTER>();
            areaMainMaster = new List<TB_M_AREA_MAIN>();
            abnormalConditionMaster = new List<TB_M_ABNORMAL_CONDITION>();
            reasonQhold = new List<TB_M_REASON_QHOLD>();
            qholdlogVin = new List<TB_M_QHOLDLOG_VIN>();
            originalcolorMaster = new List<TB_M_COLOR_MASTER>();
        }
    }
}
