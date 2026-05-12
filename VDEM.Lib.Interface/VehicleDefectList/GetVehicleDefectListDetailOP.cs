using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleDefectList
{
    [DataContract]
    public class GetVehicleDefectListDetailOP : OutputDto
    {
        [DataMember]
        public string ItemImage { get; set; }

        public GetVehicleDefectListDetailOP()
        {
            ItemImage = string.Empty;
        }
    }
}
