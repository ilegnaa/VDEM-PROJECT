using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    [DataContract]
    public class PutVehicleDetailsFromQRCodeIP : InputDto
    {
        [DataMember]
        public List<VehicleDetails> VehicleDetails { get; set; }
        public PutVehicleDetailsFromQRCodeIP()
        {
            VehicleDetails = new List<VehicleDetails>();
        }
    }

    [DataContract]
    public class VehicleDetails
    {
        [DataMember]
        public string suffixCode { get; set; }
        [DataMember]
        public string colorCode { get; set; }
        [DataMember]
        public string bodyNo { get; set; }
        [DataMember]
        public string vehicleId { get; set; }
        [DataMember]
        public string vin { get; set; }
        [DataMember]
        public string paint { get; set; }
        [DataMember]
        public string manualCode { get; set; }
        [DataMember]
        public string ADM { get; set; }
        [DataMember]
        public string toe { get; set; }
        [DataMember]
        public string s_t { get; set; }
        [DataMember]
        public string drum { get; set; }
        [DataMember]
        public string brake { get; set; }
        [DataMember]
        public string opt1 { get; set; }
        [DataMember]
        public string opt2 { get; set; }
        [DataMember]
        public string vehicleInfoCode { get; set; }
    }
}
