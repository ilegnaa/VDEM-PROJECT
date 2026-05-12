using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.InspectionFrequencyMaster
{
    [DataContract]
    public class GetInspectionFreqDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetInspectionFreqDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
