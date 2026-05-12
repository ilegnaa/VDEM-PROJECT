using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.HenkatenDetails
{
    [DataContract]
    public class GetHenkatenVehicleDetailsOP : OutputDto
    {
        // List to hold the vehicle details
        [DataMember]
        public List<HenkatenVehicleDetail> VehicleDetails { get; set; }

        // Constructor to initialize the VehicleDetails list
        public GetHenkatenVehicleDetailsOP()
        {
            VehicleDetails = new List<HenkatenVehicleDetail>();
        }
    }

    // Assuming this is the class that represents the individual vehicle details
    [DataContract]
    public class HenkatenVehicleDetail
    {
        [DataMember]
        public string VIN { get; set; }

        [DataMember]
        public string BodyNo { get; set; }

        [DataMember]
        public string AssemblySeqNo { get; set; }
        [DataMember]
        public string Model { get; set; }
        [DataMember]
        public string Brand { get; set; }

        [DataMember]
        public string SuffixCd { get; set; }

        [DataMember]
        public string ColorCd { get; set; }

        [DataMember]
        public string CreatedDate { get; set; }

        [DataMember]
        public string CreatedBy { get; set; }

        [DataMember]
        public string shiftName { get;set; }
        [DataMember]
        public string marriedASSEMBLY_SEQ_NO { get; set; }
        [DataMember]
        public string marriedBODY_NO { get; set; }
        [DataMember]
        public string marriedVIN { get; set; }
        
    }
}
