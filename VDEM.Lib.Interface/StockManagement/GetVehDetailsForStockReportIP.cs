using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.StockManagement
{
    [DataContract]
    public class GetVehDetailsForStockReportIP : InputDto
    {
        [DataMember]
        public string locationPKId { get; set; }
        public GetVehDetailsForStockReportIP()
        {
            locationPKId = string.Empty;
        }
    }
}
