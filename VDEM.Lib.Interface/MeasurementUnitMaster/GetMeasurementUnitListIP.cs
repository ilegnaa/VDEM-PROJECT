using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.MeasurementUnitMaster
{
    [DataContract]
    public class GetMeasurementUnitListIP : InputDto
    {
        [DataMember]
        public string isActive { get; set; }


        [DataMember]
        public string plantName { get; set; }



        public GetMeasurementUnitListIP()
        {
            isActive = string.Empty;
            plantName = string.Empty;
            
        }
    }
}
