using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    [DataContract]
    public class GetVehicleDetailsOP : OutputDto
    {
        [DataMember]
        public VW_R_VEHICLE vehicleDetails { get; set; }

        [DataMember]
        public List<VW_R_VEHICLE> VehicleDetailsList { get; set; }

        [DataMember]
        public List<VW_R_SUBASSEMBLY> SubassyDetails { get; set; }

        [DataMember]

        public List<VehicleSubAssyList> VehicleSubAssyList { get; set; }

        public GetVehicleDetailsOP()
        {
            vehicleDetails = new VW_R_VEHICLE();
            VehicleDetailsList = new List<VW_R_VEHICLE> ();
            SubassyDetails = new List<VW_R_SUBASSEMBLY> ();
            VehicleSubAssyList = new List<VehicleSubAssyList> ();
        }
    }
    public class VehicleSubAssyList
    {
        public string VIN { get; set; }
        public string MODEL_NAME { get; set; }
        public string BRAND_NAME { get; set; }
    }
}
