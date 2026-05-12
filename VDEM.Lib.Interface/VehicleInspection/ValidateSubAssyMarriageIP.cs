using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database.Enumerators;
using System.Text;

namespace VDEM.Lib.Interface.VehicleInspection
{
    [DataContract]
    public class ValidateSubAssyMarriageIP : InputDto
    {
        [DataMember]
        public string subAssyPartNum { get; set; }
        [DataMember]
        public string VIN { get; set; }
        [DataMember]
        public bool IsColorRequired { get; set; }
        [DataMember]
        public bool IsTwoCharacterSuffix { get; set; }
        [DataMember]
        public string ScannedQRCode { get; set; }
        [DataMember]
        public int partMasterId { get; set; }
        public ValidateSubAssyMarriageIP()
        {
            subAssyPartNum = string.Empty;
            VIN = string.Empty;
            IsColorRequired = false;
            IsTwoCharacterSuffix = false;
            ScannedQRCode=string.Empty;
            partMasterId = 0;
        }
    }      
}
