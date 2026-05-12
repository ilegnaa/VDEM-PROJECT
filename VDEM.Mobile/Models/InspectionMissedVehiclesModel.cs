using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{
   public class InspectionMissedVehiclesModel
    {
        public string SerialNumber { get; set; }
        public string VINNO { get; set; }
        public string BodyNO { get; set; }
        public string AssyNO { get; set; }
        public double PK_ID_VEHICLE { get; set; }
        public bool IsSubAssy { get; set; }
    }
}
