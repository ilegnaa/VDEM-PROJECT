using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleTransaction
{

    [DataContract]
    public class PostInspectionMissVehicleDetailsIP : InputDto
    {
        [DataMember]
        public string processCode { get; set; }
        [DataMember]
        public List<double> vehicleID { get; set; }
        [DataMember]
        public int DivisionId { get; set; }
        public PostInspectionMissVehicleDetailsIP()
        {
            processCode = string.Empty;
            vehicleID = new List<double>();
            DivisionId = 0;
        }
    }
}
