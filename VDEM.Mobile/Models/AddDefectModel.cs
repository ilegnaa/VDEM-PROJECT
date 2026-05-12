using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace VDEM.Mobile.Models
{
    public class AddDefectModel
    {
        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("vehicleURN")]
        public string VehicleURN { get; set; }

        [JsonProperty("userId")]
        public string UserId { get; set; }

        [JsonProperty("processCode")]
        public string ProcessCode { get; set; }

        [JsonProperty("shiftId")]
        public string ShiftId { get; set; }

        [JsonProperty("defects")]
        public DefectDetails[] Defects { get; set; }
    }
    public partial class DefectDetails
    {
        [JsonProperty("declarationType")]
        public string DeclarationType { get; set; }

        [JsonProperty("shopId")]
        public string ShopId { get; set; }

        [JsonProperty("categoryId")]
        public string CategoryId { get; set; }

        [JsonProperty("areaId")]
        public string AreaId { get; set; }

        [JsonProperty("rankId")]
        public string RankId { get; set; }

        [JsonProperty("defectImageInByte")]
        public byte[] DefectImageInByte { get; set; }

        [JsonProperty("defectDescription")]
        public string DefectDescription { get; set; }
    }


    public class AddDefectResponse
    {
        [JsonProperty("PK_ID")]
        public long PkId { get; set; }

        [JsonProperty("returnValue")]
        public long ReturnValue { get; set; }

        [JsonProperty("returnMessage")]
        public string ReturnMessage { get; set; }
    }
}


