using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System;

namespace VDEM.Lib.Interface.VinmsSearch
{
    [DataContract]
    public class GetVinmsListOP : OutputDto
    {
        [DataMember]
        public List<TB_R_VEHICLE> vehicleMaster { get; set; }

        [DataMember]
        public List<vehDetail> vehicleList { get; set; }

        [DataMember]
        public string KakuCount { get; set; }

        [DataMember]
        public string ScanPendingCount { get; set; }

        public GetVinmsListOP()
        {
            vehicleMaster = new List<TB_R_VEHICLE>();
            vehicleList = new List<vehDetail>();
            KakuCount = string.Empty;
            ScanPendingCount = string.Empty;
        }
    }

    public class vehDetail
    {
        public DateTime R0ScanDate { get; set; }
        public TimeSpan R0ScanTime { get; set; }
        public string R0ScanShift { get; set; }
        public string VinNumber { get; set; }
        public string BodyNo { get; set; }
        public string BrandName { get; set; }
        public string SuffixCode { get; set; }
        public string ColorCode { get; set; }
        public bool IsScanDocPresent { get; set; }
        public string KakuStatus { get; set; }
        public string ModelName { get; set; }


        public vehDetail()
        {
            VinNumber = string.Empty; ;
            SuffixCode = string.Empty;
            ColorCode = string.Empty;
            IsScanDocPresent = false;
            KakuStatus = string.Empty;
            BodyNo = string.Empty;
            BrandName = string.Empty;
            R0ScanTime = DateTime.Now.TimeOfDay;
            R0ScanShift = string.Empty;
            ModelName = string.Empty;
        }
    }

}
