using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ShiftMaster
{
    [DataContract]
    public class GetShiftMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_COMPANY_MASTER> companyMaster { get; set; }
        
        [DataMember]
        public List<TB_M_BRAND_NAME> brandMaster { get; set; }

        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }
        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> manualMaster { get; set; }
        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> tmpMaster { get; set; }

        public GetShiftMasterOP()
        {
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
           divisionMaster = new List<TB_M_DIVISION_MASTER>();
            companyMaster = new List<TB_M_COMPANY_MASTER>();
            brandMaster = new List<TB_M_BRAND_NAME>();
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            manualMaster = new List<TB_M_MANUAL_SFX_MAP>();
            tmpMaster = new List<TB_M_MANUAL_SFX_MAP>();
        }
    }
}
