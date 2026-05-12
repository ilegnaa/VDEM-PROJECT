using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleInspection;

namespace VDEM.Lib.Interface.RepairDefectDetails
{
    public class PostDefectDetailsIP :InputDto
    {
        [DataMember]
        public int shiftId { get; set; }
        [DataMember]
        public double pkIdVehicle { get; set; }
        [DataMember]
        public double pkIdVehicleDefectH { get; set; }
        [DataMember]
        public string inLineRepairDecision { get; set; }
        [DataMember]
        public string inLineRepairComment { get; set; }
        
        [DataMember]
        public List<SubAssyMarriageDefectDetails> SubAssyMarriageDefectDetails { get; set; }
        [DataMember]
        public string VIN { get; set; }
        [DataMember]
        public string processCode { get; set; }




    }
}
