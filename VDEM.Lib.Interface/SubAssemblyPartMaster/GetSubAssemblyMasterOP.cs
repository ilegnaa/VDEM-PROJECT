using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SubAssemblyMaster
{
    [DataContract]
    public class GetSubAssemblyMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> departmentMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_COMPANY_MASTER> companyMaster { get; set; }

        [DataMember]
        public List<TB_M_AREA_MAIN> areaMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> rankMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> respMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> abnormalMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_CATAGORY_MASTER> defectCategoryMaster { get; set; }

        [DataMember]
        public List<TB_M_ZONE_MASTER> zoneMaster { get; set; }

        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_PART_MASTER> subAssemblyMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> marriageLineMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> defectprocessMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_SFX_MAP> lineSfxMap { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> suffixMaster { get; set; }

        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_SFX_MAP> subAssemblySuffixMap { get; set; }

        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> katashikiMaster { get; set; }


        public GetSubAssemblyMasterOP()
        {
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            companyMaster = new List<TB_M_COMPANY_MASTER>();
            areaMaster = new List<TB_M_AREA_MAIN>();
            rankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            respMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            abnormalMaster = new List<TB_M_ABNORMAL_CONDITION>();
            defectCategoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            zoneMaster = new List<TB_M_ZONE_MASTER>();
            subAssemblyMaster = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            marriageLineMaster = new List<TB_M_LINE_MASTER>();
            defectprocessMaster = new List<TB_M_PROCESS_MASTER>();
            suffixMaster = new List<TB_M_MANUAL_SFX_MAP>();
            subAssemblySuffixMap = new List<TB_M_SUB_ASSEMBLY_SFX_MAP>();
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
        }
    }
}