using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMaster
{
    [DataContract]
    public class GetSpecCheckItemMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> departmentMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_AREA_MAIN> areaMainMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_SPEC_CONDITION_MAP> defectMap { get; set; }

        [DataMember]
        public List<TB_M_INSPECTION_METHOD_MASTER> inspMethodMaster { get; set; }

        [DataMember]
        public List<TB_M_INSPECTION_FREQ_MASTER> inspFrequencyMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> defectRankMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_PRIORITY_MASTER> defectPriorityMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> defectResponsibilityMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_CATAGORY_MASTER> defectCategoryMaster { get; set; }

        [DataMember]
        public List<TB_M_ZONE_MASTER> zoneMaster { get; set; }

        [DataMember]
        public List<TB_M_SYSTEM_MASTER> systemMaster { get; set; }

        [DataMember]
        public List<TB_M_VEH_FUNCTION_MASTER> vehicleFunctionMaster { get; set; }

        [DataMember]
        public List<TB_M_RE_INSPECTION_LOC_MASTER> reInspectionLocationMaster { get; set; }

        [DataMember]
        public List<TB_M_MFG_PROCESS_CAT_MASTER> mfgCategoryMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckListMaster { get; set; }

        [DataMember]
        public List<TB_M_GALC_STD_CONDITIONS> galcMaster { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_GROUP> abnormalGroup { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> abnormalCondition { get; set; }

        [DataMember]
        public List<string> specImagesForUploads { get; set; }

        [DataMember]
        public List<areaMainElement> areaMainEleList { get; set; }

        [DataMember]
        public List<TB_M_SPEC_ELEMENT_MASTER> specElement { get; set; }
        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }


        public GetSpecCheckItemMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            areaMainMaster = new List<TB_M_AREA_MAIN>();
            inspMethodMaster = new List<TB_M_INSPECTION_METHOD_MASTER>();
            inspFrequencyMaster = new List<TB_M_INSPECTION_FREQ_MASTER>();
            defectRankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            defectPriorityMaster = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            defectResponsibilityMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            defectCategoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            zoneMaster = new List<TB_M_ZONE_MASTER>();
            systemMaster = new List<TB_M_SYSTEM_MASTER>();
            defectMap = new List<TB_M_PROCESS_SPEC_CONDITION_MAP>();
            vehicleFunctionMaster = new List<TB_M_VEH_FUNCTION_MASTER>();
            reInspectionLocationMaster = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            mfgCategoryMaster = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
            specCheckListMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            galcMaster = new List<TB_M_GALC_STD_CONDITIONS>();
            specImagesForUploads = new List<string>();
            abnormalGroup = new List<TB_M_ABNORMAL_GROUP>();
            abnormalCondition = new List<TB_M_ABNORMAL_CONDITION>();
            areaMainEleList = new List<areaMainElement>();
            specElement = new List<TB_M_SPEC_ELEMENT_MASTER>();
        }
    }
    public class areaMainElement
    {
        public string areaMain { get; set; }
        public string areaElement { get; set; }
    }
}
