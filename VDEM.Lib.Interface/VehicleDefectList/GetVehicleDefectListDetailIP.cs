using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleDefectList
{
    [DataContract]
    public class GetVehicleDefectListDetailIP : InputDto
    {
        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string ImagePath { get; set; }

        public GetVehicleDefectListDetailIP()
        {
            applicationPath = string.Empty;
            ImagePath = string.Empty;
        }
    }
}
