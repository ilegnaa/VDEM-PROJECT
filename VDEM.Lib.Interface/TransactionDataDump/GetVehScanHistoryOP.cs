using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using static VDEM.Lib.Interface.TransactionDataDump.vehDetails;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    public class GetVehScanHistoryOP : OutputDto
    {
        [DataMember]
        public vehDetails vehDetails { get; set; }

        [DataMember]
        public List<scanDetails> scanDetailsList { get; set; }

        public GetVehScanHistoryOP()
        {
            vehDetails= new vehDetails();
            scanDetailsList = new List<scanDetails>();

        }
    }

    public class vehDetails
    {
        public string VehicleBodyNo { get; set; }
        public string VehicleSuffix { get; set; }
        public string VehicleCOlor { get; set; }
        public string VinNo { get; set; }
        public string Brand { get; set; }
        public string Grade { get; set; }
        public string EngineType { get; set; }
        public string Transmission { get; set; }
        public string Drive { get; set; }
        public string Handle { get; set; }
        public string Fuel { get; set; }
        public string Destination { get; set; }
        public DateTime VehN0Date { get; set; }
        public DateTime VehR0Date { get; set; }
        public DateTime VehH0Date { get; set; }

        public vehDetails()
        {
            VehicleBodyNo = string.Empty;
            VehicleSuffix = string.Empty;
            VehicleCOlor = string.Empty;
            VinNo = string.Empty;
            Brand = string.Empty;
            Grade = string.Empty;
            EngineType = string.Empty;
            Transmission = string.Empty;
            Drive = string.Empty;
            Handle = string.Empty;
            Fuel = string.Empty;
            Destination = string.Empty;
        }

        public class scanDetails
        {
            public string SL_NO { get; set; }
            public string SCAN_POINTS { get; set; }
            public string SCAN_TYPE { get; set; }
            public string SCAN_SHOP { get; set; }
            public string PROCESS_NAME { get; set; }
            public string SCANNED_BY { get; set; }
            public DateTime SCAN_DATE { get; set; }
            public TimeSpan SCAN_TIME { get; set; }
           /* public DateTime SCAN_DATE_TIME { get; set; }*/
            public string VEHICLE_ENTRY { get; set; }
            public string INSPECTED_SHIFT { get; set; }
            public string LINE_CODE { get; set; }

            public scanDetails()
            {
                SL_NO = string.Empty;
                SCAN_POINTS = string.Empty;
                SCAN_TYPE = string.Empty;
                SCAN_SHOP = string.Empty;
                VEHICLE_ENTRY = string.Empty;
                INSPECTED_SHIFT= string.Empty;
                LINE_CODE = string.Empty;
                SCAN_DATE = DateTime.Today;
                SCAN_TIME = TimeSpan.Zero;
                SCANNED_BY= string.Empty;
            }
        }
    }
}
