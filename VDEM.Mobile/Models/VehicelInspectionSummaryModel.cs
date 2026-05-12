using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{
    public class VehicelInspectionSummaryRequest
    {
        [JsonProperty("userId")]
        public string userId { get; set; }

        [JsonProperty("shiftId")]
        public int shiftId { get; set; }

        [JsonProperty("processCode")]
        public string processCode { get; set; }
    }

    public class VehicleInspectionSummaryResponse
    {
        public int totalVehicleInspected { get; set; }
        public int freshVehicles { get; set; }
        public int reInspectionVehicles { get; set; }
        public int pendingVehicles { get; set; }
        public int totalDefectsIdentified { get; set; }
        public int defectAdded { get; set; }
        public int declarationAdded { get; set; }
        public int ItemsChecked { get; set; }
    }
}
