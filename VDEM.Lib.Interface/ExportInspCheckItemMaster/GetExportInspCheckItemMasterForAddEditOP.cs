using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ExportInspCheckItemMaster
{
    [DataContract]
    public class GetExportInspCheckItemMasterForAddEditOP : OutputDto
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
        public List<TB_M_AREA_MASTER> areaMaster { get; set; }

        [DataMember]
        public List<TB_M_AREA_MAIN> areaMainMaster { get; set; }

        [DataMember]
        public List<TB_M_INSPECTION_FREQ_MASTER> inspFrequencyMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_PRIORITY_MASTER> defectPriorityMaster { get; set; }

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
        public List<TB_M_ABNORMAL_GROUP> abnormalityGroup { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> abnormalityCondition { get; set; }

        [DataMember]
        public List<TB_M_UOM_MASTER> uomMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> defectRankMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> defectRespMaster { get; set; }

        [DataMember]
        public List<TB_M_INSPECTION_METHOD_MASTER> inspMethodMaster { get; set; }
        [DataMember]
        public List<TB_M_INSP_CHECKITEM> inspCheckItemMasterList { get; set; }
        [DataMember]
        public List<string> checkItemImagesForUploads { get; set; }
        [DataMember]
        public List<abnormalGrpCon> abnormalGrpConLst { get; set; }

        [DataMember]
        public List<areaMainElement> areaMainElementList { get; set; }
        [DataMember]
        public List<TB_M_DIVISION_MASTER> DivisionMaster { get; set; }

        public GetExportInspCheckItemMasterForAddEditOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            areaMaster = new List<TB_M_AREA_MASTER>();
            areaMainMaster = new List<TB_M_AREA_MAIN>();
            inspFrequencyMaster = new List<TB_M_INSPECTION_FREQ_MASTER>();
            defectPriorityMaster = new List<TB_M_DEFECT_PRIORITY_MASTER>();
            defectCategoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            zoneMaster = new List<TB_M_ZONE_MASTER>();
            systemMaster = new List<TB_M_SYSTEM_MASTER>();
            vehicleFunctionMaster = new List<TB_M_VEH_FUNCTION_MASTER>();
            reInspectionLocationMaster = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            mfgCategoryMaster = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
            abnormalityGroup = new List<TB_M_ABNORMAL_GROUP>();
            abnormalityCondition = new List<TB_M_ABNORMAL_CONDITION>();
            uomMaster = new List<TB_M_UOM_MASTER>();
            inspCheckItemMasterList = new List<TB_M_INSP_CHECKITEM>();
            checkItemImagesForUploads = new List<string>();
            abnormalGrpConLst = new List<abnormalGrpCon>();
            areaMainElementList = new List<areaMainElement>();
            DivisionMaster = new List<TB_M_DIVISION_MASTER>();
        }
    }

    public class abnormalGrpCon
    {
        public string abnormalGroup { get; set; }
        public string abnormalCondition { get; set; }
    }

    public class areaMainElement
    {
        public string areaMain { get; set; }
        public string areaElement { get; set; }
    }
}
