using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    public class GetTransactionShopWiseDOKDetailsIP : InputDto
    {
        [DataMember]
        public string fromdate { get; set; }

        [DataMember]
        public string todate { get; set; }
        [DataMember]
        public int defectDataType { get; set; }
        [DataMember]
        public string reportType { get; set; }

        public GetTransactionShopWiseDOKDetailsIP()
        {
            fromdate = string.Empty;
            todate = string.Empty;
            defectDataType = 0;
            reportType = string.Empty;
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
            StartTime = string.Empty;
            EndTime = string.Empty;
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
