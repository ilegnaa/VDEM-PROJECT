using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.MeasurementUnitMaster
{
    [DataContract]
    public class GetMeasurementUnitDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetMeasurementUnitDetailIP()
        {
            pkId = string.Empty;
        }
    }
}
