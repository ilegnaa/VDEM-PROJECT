using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class GetVehicleManualDeleteOP : OutputDto
    {
        [DataMember]
        public List<object> deletedRecords { get; set; }
        public GetVehicleManualDeleteOP()
        {
            deletedRecords = new List<object>();
        }
    }
}
