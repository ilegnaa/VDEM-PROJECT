using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class GetVehicleManualDeleteIP : InputDto
    {
        [DataMember]
        public List<int> pkId { get; set; }
        public GetVehicleManualDeleteIP()
        {
            pkId = new List<int>();
        }
    }
}
