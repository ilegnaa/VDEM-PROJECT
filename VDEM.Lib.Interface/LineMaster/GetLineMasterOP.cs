using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.LineMaster
{
    [DataContract]
    public class GetLineMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_USER_DEPT_MASTER> departmentMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_COMPANY_MASTER> companyMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> suffixMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }
        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> tmpMaster { get; set; }
        [DataMember]
        public bool isPostPlantPresent { get; set; }

        [DataMember]
        public List<TB_M_GALC_STD_CONDITIONS> galcMaster { get; set; }


        public GetLineMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            departmentMaster = new List<TB_M_USER_DEPT_MASTER>();
            companyMaster = new List<TB_M_COMPANY_MASTER>();
            suffixMaster = new List<TB_M_MANUAL_SFX_MAP>();
            isPostPlantPresent = false;
            processMaster = new List<TB_M_PROCESS_MASTER>();
            galcMaster = new List<TB_M_GALC_STD_CONDITIONS>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            tmpMaster = new List<TB_M_MANUAL_SFX_MAP>();
        }
    }
}