using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionFrequencyMaster
{
    [DataContract]
    public class GetInspectionFreqMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSPECTION_FREQ_MASTER> inspectionFreqMaster { get; set; }


        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }
        public GetInspectionFreqMasterOP()
        {
            inspectionFreqMaster = new List<TB_M_INSPECTION_FREQ_MASTER>();
          
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
