using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMaster
{
    [DataContract]
    public class GetProcessMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> departmentMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }


        [DataMember]
        public List<TB_M_SUFFIX_MASTER> SuffixMaster { get; set; }


        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> KatMaster { get; set; }


        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_PITCH_MASTER> pitchMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> DefectRespMaster { get; set; }
        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_MFG_PROCESS_CAT_MASTER> mfgprocessCategoryMaster { get; set; }

        [DataMember]
        public List<TB_R_VEH_PR_SCAN_HIST> ProcessScanMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> ModelMaster { get; set; }
        [DataMember]
        public List<TB_R_VEHICLE> vehicleMaster { get; set; }

        [DataMember]
        public List<TB_R_SUBASSEMBLY> AssemblyMaster { get; set; }
        public GetProcessMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
            pitchMaster = new List<TB_M_LINE_PITCH_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            mfgprocessCategoryMaster = new List<TB_M_MFG_PROCESS_CAT_MASTER>();
            vehicleMaster = new List<TB_R_VEHICLE>();
            AssemblyMaster = new List<TB_R_SUBASSEMBLY>();
            ModelMaster = new List<TB_M_MODEL_MASTER>();
            ProcessScanMaster = new List<TB_R_VEH_PR_SCAN_HIST>();
            SuffixMaster = new List<TB_M_SUFFIX_MASTER>();
            KatMaster = new List<TB_M_KATASHIKI_MASTER>();
            DefectRespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
        }
    }
}
