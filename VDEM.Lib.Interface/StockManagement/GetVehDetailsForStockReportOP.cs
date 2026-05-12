using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.StockManagement
{
    [DataContract]
    public class GetVehDetailsForStockReportOP : OutputDto
    {
        [DataMember]
        public List<vehicleDetailsForStockReport> vehicleDetailsForStockReport { get; set; }

        public GetVehDetailsForStockReportOP()
        {
            vehicleDetailsForStockReport = new List<vehicleDetailsForStockReport>();
        }
    }

    public class vehicleDetailsForStockReport
    {
        public string BODY_NO { get; set; }
        public string SUFFIX { get; set; }
        public string COLOR { get; set; }
        public string VIN { get; set; }
        public string DEFECT_1 { get; set; }
        public string DEFECT_2 { get; set; }
        public string DEFECT_3 { get; set; }
        public string DEFECT_4 { get; set; }
        public string DEFECT_5 { get; set; }
        public string LOCATION { get; set; }
        public string TRACKED_TIME { get; set; }
    }

}
