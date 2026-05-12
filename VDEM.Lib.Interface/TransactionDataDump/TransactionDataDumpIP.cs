using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    public class TransactionDataDumpIP : InputDto
    {
        [DataMember]
        public string fromdate { get; set; }

        [DataMember]
        public string todate { get; set; }

        [DataMember]
        public string shift { get; set; }

        [DataMember]
        public string division { get; set; }

        [DataMember]
        public string qrCodeFilePath { get; set; }

        [DataMember]
        public string ImagePathPrefix { get; set; }

        [DataMember]
        public string ImagePath { get; set; }

        [DataMember]
        public bool ImageRequired { get; set; }

        [DataMember]
        public string ShiftName { get; set; }

        [DataMember]
        public bool ScanHistoryPageRequired { get; set; }

        public TransactionDataDumpIP()
        {
            fromdate = string.Empty;
            todate = string.Empty;
            shift = string.Empty;
            division = string.Empty;
            qrCodeFilePath = string.Empty;
            ImagePathPrefix = string.Empty;
            ImagePath = string.Empty;
            ImageRequired = false;
            ShiftName = string.Empty;
            ScanHistoryPageRequired = false;
            CSInspection = 0;
            CngInspection = 0;
            RclInspection = 0;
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
        [DataMember]
        public int CSInspection { get; set; }
        [DataMember]
        public int CngInspection { get; set; }
        [DataMember]
        public int RclInspection { get; set; }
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
    }
}
