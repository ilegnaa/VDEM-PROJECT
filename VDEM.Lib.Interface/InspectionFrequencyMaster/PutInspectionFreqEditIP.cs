using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionFrequencyMaster
{
    [DataContract]
    public class PutInspectionFreqEditIP : InputDto
    {
        [DataMember]
        public TB_M_INSPECTION_FREQ_MASTER inspectionFreqMaster { get; set; }

        public PutInspectionFreqEditIP()
        {
            inspectionFreqMaster = new TB_M_INSPECTION_FREQ_MASTER();
        }
    }
}
