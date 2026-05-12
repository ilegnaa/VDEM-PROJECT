using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleDefectAnalysisList
{
    [DataContract]
    public class GetVehicleDefectAnalysisListMasterIP : InputDto
    {
        [DataMember]
        public int DivisionId { get; set; }
        public GetVehicleDefectAnalysisListMasterIP()
        {
            DivisionId = 0;
        }
    }
}
