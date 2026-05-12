using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelMaster
{
    [DataContract]
    public class GetModelMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_TIMING_MASTER> shiftTiming { get; set; }

        [DataMember]
        public string reportUrlOffline { get; set; }
        [DataMember]
        public string reportUrlOfflineAllShift { get; set; }

        [DataMember]
        public string reportUrlLine { get; set; }

        [DataMember]
        public string reportUrlLineDpv { get; set; }

        [DataMember]
        public string reportUrlPlant { get; set; }

        [DataMember]
        public string reportUrlPlantDpv { get; set; }

        [DataMember]
        public string OfflinePKID { get; set; }

        [DataMember]
        public string FinalPKID { get; set; }

        [DataMember]
        public string KakuPKID { get; set; }

        [DataMember]
        public string reportUrlExport { get; set; }

        [DataMember]
        public string reportUrlExportDpv { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineCodeMaster { get; set; }

        public GetModelMasterOP()
        {
            modelMaster = new List<TB_M_MODEL_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            shiftTiming = new List<TB_M_SHIFT_TIMING_MASTER>();
            reportUrlOffline = string.Empty;
            reportUrlLine = string.Empty;
            reportUrlLineDpv = string.Empty;
            reportUrlPlant = string.Empty;
            reportUrlPlantDpv = string.Empty;
            OfflinePKID = string.Empty;
            FinalPKID = string.Empty;
            KakuPKID = string.Empty;
            reportUrlExport = string.Empty;
            reportUrlExportDpv = string.Empty;
            lineCodeMaster = new List<TB_M_LINE_MASTER>();
        }
    }
}