using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    public class GetPendingInspDetailsIP : InputDto
    {
        [DataMember]
        public string shift { get; set; }
        [DataMember]
        public string fromdate { get; set; }
        [DataMember]
        public string todate { get; set; }

        [DataMember]
        public string division { get; set; }


        public GetPendingInspDetailsIP()
        {
            division = string.Empty;
            shift = string.Empty;
            fromdate = string.Empty;
            todate = string.Empty;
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
    }
}
