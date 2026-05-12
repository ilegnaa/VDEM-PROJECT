using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{
    public class VehicleScanValidationModel
    {
        public decimal PK_ID_HENKATEN { get; set; }
        public decimal PK_ID_PROCESS { get; set; }  
        public string ACTION_DESCRIPTION { get; set; }
        public bool IS_CLOSED { get; set; }
    }
}
