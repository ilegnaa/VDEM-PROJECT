using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    [DataContract]
    public class GetInspMissVehicleDetailsIP : InputDto
    {
        [DataMember]
        public string processCode { get; set; }
        [DataMember]
        public bool IsSubAssy { get; set; }
        public GetInspMissVehicleDetailsIP()
        {
            processCode = string.Empty;
            IsSubAssy = false;
        }
    }
   
}

