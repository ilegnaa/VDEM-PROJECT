using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class GetVehicleManualMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> vehManualMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_MASTER> manualCodes { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> katashikiMaster { get; set; }

        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }

        [DataMember]
        public List<ManualCode> manualList { get; set; }

        public GetVehicleManualMasterOP()
        {
            vehManualMaster = new List<TB_M_MANUAL_SFX_MAP>();
            manualCodes = new List<TB_M_MANUAL_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
            manualList = new List<ManualCode>();
        }

    }
    public class ManualCode
    {
        public string vehManualCode { get; set; }
        public string vehSuffixCode { get; set; }
        public string VehkatashikiCode { get; set; }
        public string PK_ID_PLANT { get; set; }

    }

}
