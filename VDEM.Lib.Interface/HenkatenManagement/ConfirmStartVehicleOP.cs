using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenManagement
{
    
    [DataContract]
    public class ConfirmStartVehicleOP : OutputDto
    {
        [DataMember]
        public bool IsSameVehicle { get; set; }
        [DataMember]
        public string StartVIN { get; set; }
        [DataMember]
        public string Start_SUB_ASSY { get; set; }
        public ConfirmStartVehicleOP()
        {
            IsSameVehicle = false;
            StartVIN = string.Empty;
            Start_SUB_ASSY = string.Empty;


        }
    }
}
