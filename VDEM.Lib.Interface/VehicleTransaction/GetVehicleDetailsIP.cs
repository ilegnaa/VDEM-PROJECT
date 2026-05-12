using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;


namespace VDEM.Lib.Interface.VehicleTransaction
{
    public class GetVehicleDetailsIP : InputDto
    {
        [DataMember]
        public string vinNo { get; set; }

        [DataMember]
        public List<string> vehicles { get; set;}

        [DataMember]
        public bool IsSubLine { get; set; }

        [DataMember]
        public List<int> VehicleId { get; set; }
        public GetVehicleDetailsIP()
        {
            vinNo = string.Empty;
            IsSubLine = false;
            vehicles = new List<string>();
            VehicleId = new List<int>();
        }
    }
}
