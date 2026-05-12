using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    [DataContract]
    public class GetInspMissVehicleDetailsOP : OutputDto
    {
        [DataMember]
        public List<PendingVehicleDetails> pendingVehicleDetails { get; set; }
        public GetInspMissVehicleDetailsOP()
        {
            pendingVehicleDetails = new List<PendingVehicleDetails>();
        }
    }
    
}
