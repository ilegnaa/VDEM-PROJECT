using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleInspection
{
    
    [DataContract]
    public class ValidateSubAssyMarriageOP : OutputDto
    {
        [DataMember]
        public bool ISKatashikiMismatch { get; set; }
        [DataMember]
        public bool IsSuffixMismatch { get; set; }
        [DataMember]
        public bool IsColorMismatch { get; set; }
        public ValidateSubAssyMarriageOP()
        {
            ISKatashikiMismatch = false;
            IsColorMismatch = false;
            IsSuffixMismatch = false;
        }
    }
}
