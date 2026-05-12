using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    public class GetDefectDetailsIP : InputDto
    {
        [DataMember]
        public string defectNo { get; set; }
        [DataMember]
        public string ImagePathPrefix { get; set; }

        public GetDefectDetailsIP()
        {
            defectNo = string.Empty;
            ImagePathPrefix = string.Empty;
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
        public string StartTime { get; set; }
        [DataMember]
        public string EndTime { get; set; }
    }
}
