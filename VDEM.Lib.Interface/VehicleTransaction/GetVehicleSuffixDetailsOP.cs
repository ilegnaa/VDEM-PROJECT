using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    [DataContract]
    public class GetVehicleSuffixDetailsOP : OutputDto
    {
        [DataMember]
        public List<string> suffixCodes { get; set; }
    }
}