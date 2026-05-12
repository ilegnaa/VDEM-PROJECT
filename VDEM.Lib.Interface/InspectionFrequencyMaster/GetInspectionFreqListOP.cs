using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionFrequencyMaster
{
    [DataContract]
    public class GetInspectionFreqListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSPECTION_FREQ_MASTER> inspectionFreqMaster { get; set; }

        public GetInspectionFreqListOP()
        {
            inspectionFreqMaster = new List<TB_M_INSPECTION_FREQ_MASTER>();
        }
    }
}
