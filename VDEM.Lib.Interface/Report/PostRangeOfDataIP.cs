using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.Report
{
    public class PostRangeOfDataIP: InputDto
    {
        [DataMember]
        public string fromDate { get; set; }
        [DataMember]
        public string toDate { get; set; }
        [DataMember]
        public string fromDate1 { get; set; }
        [DataMember]
        public string toDate1 { get; set; }
        [DataMember]
        public string ReportType { get; set; }
        [DataMember]
        public string DPVNO { get; set; }
        [DataMember]
        public string lineId { get; set; }
        [DataMember]
        public string shopId { get; set; }
        [DataMember]
        public string rankId { get; set; }
        [DataMember]
        public string shift { get; set; }
        [DataMember]
        public string qtr { get; set; }
        [DataMember]

        public int CSInspection { get; set; }
        [DataMember]
        public int FunctionInspection { get; set; }
        [DataMember]
        public int TrimInspection { get; set; }
        [DataMember]
        public int KakuInspection { get; set; }
        [DataMember]
        public int OfflineInspection { get; set; }
        [DataMember]
        public int FinalInspection { get; set; }
        [DataMember]
        public int ManufacturingLine { get; set; }
        [DataMember]
        public int PPOInspection { get; set; }
        [DataMember]
        public int MiniOffline { get; set; }
        [DataMember]
        public int OnlineReConfirmation { get; set; }
        [DataMember]
        public string StartTime_2022 { get; set; }
        [DataMember]
        public string EndTime_2022 { get; set; }
        public PostRangeOfDataIP()
        {
            fromDate = string.Empty;
            toDate = string.Empty;
            fromDate1 = string.Empty;
            toDate1 = string.Empty;
            ReportType = string.Empty;
            DPVNO = string.Empty;
            lineId = string.Empty;
            shopId = string.Empty;
            rankId = string.Empty;
            shift = string.Empty;
            qtr = string.Empty;
            CSInspection = 0;
            FunctionInspection = 0;
            TrimInspection = 0;
            KakuInspection = 0;
            OfflineInspection = 0;
            FinalInspection = 0;
            ManufacturingLine = 0;
            PPOInspection = 0;
            MiniOffline = 0;
            OnlineReConfirmation = 0;
            StartTime_2022 = string.Empty;
            EndTime_2022 = string.Empty;
        }
        
    }
}
