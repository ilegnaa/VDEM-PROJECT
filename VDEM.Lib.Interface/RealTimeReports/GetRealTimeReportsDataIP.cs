using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.RealTimeReports
{
    [DataContract]
    public class GetRealTimeReportsDataIP : InputDto
    {
        [DataMember]
        public string ReportDate { get; set; }
        [DataMember]
        public int ShiftId { get; set; }
        [DataMember]
        public int Qtr { get; set; }
        [DataMember]
        public int LineId { get; set; }
        [DataMember]
        public int ModelId { get; set; }
        [DataMember]
        public int RepairOfflineId { get; set; }
        [DataMember]
        public int FinalLineId { get; set; }
        [DataMember]
        public int KakuLineId { get; set; }
        [DataMember]
        
        public bool isDpv { get; set; }
        [DataMember]
        public int reportType { get; set; }

        [DataMember]
        public string LineCode { get; set; }

        [DataMember]
        public int DivisionId { get; set; }
        
        [DataMember]
        public string PlantCode { get; set; }

        public GetRealTimeReportsDataIP()
        {
            ReportDate = string.Empty;
            ShiftId = 0;
            Qtr = 0;
            LineId = 0;
            ModelId = 0;
            RepairOfflineId = 0;
            FinalLineId = 0;
            KakuLineId = 0;
            isDpv = false;
            reportType = 0;
            TrimInspection = 0;
            KakuInspection = 0;
            OfflineInspection = 0;
            FinalInspection = 0;
            FunctionalInspection = 0;
            PPOInspection = 0;
            CSInspection = 0;
            CngInspection = 0;
            RclInspection = 0;
            MiniOffline = 0;
            OnlineReConfirmation = 0;
            XpressBay = 0;
            StartTime = string.Empty;
            EndTime = string.Empty;
            LineCode= string.Empty;
            DivisionId = 0;
            PlantCode = string.Empty;
        }
        [DataMember]
        public int TrimInspection { get; set; }
        [DataMember]
        public int KakuInspection { get; set; }
        [DataMember]
        public int OfflineInspection { get; set; }
        [DataMember]
        public int FinalInspection { get; set; }
        [DataMember]
        public int CngInspection { get; set; }
        [DataMember]
        public int RclInspection { get; set; }
        [DataMember]
        public int PPOInspection { get; set; }
        [DataMember]
        public int MiniOffline { get; set; }
        [DataMember]
        public int OnlineReConfirmation { get; set; }
        [DataMember]
        public int FunctionalInspection { get; set; }
        [DataMember]
        public int CSInspection { get; set; }
        [DataMember]
        public int XpressBay { get; set; }
        [DataMember]
        public string StartTime { get; set; }
        [DataMember]
        public string EndTime { get; set; }

    }
}
