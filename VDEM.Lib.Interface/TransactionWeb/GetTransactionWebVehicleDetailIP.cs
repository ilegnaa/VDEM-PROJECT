using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionWebVehicleDetailIP : InputDto
    {
        [DataMember]
        public string vinNo { get; set; }

        [DataMember]
        public string lineId { get; set; }

        [DataMember]
        public bool isVehicleR0 { get; set; }

        [DataMember]
        public bool isExportVehicle { get; set; }

        [DataMember]
        public bool isVehiclePrint { get; set; }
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
        public int RclInspection { get;set ; }
        [DataMember]
        public int CngInspection { get; set; }
        [DataMember]
        public int XpressBay { get; set; }
        [DataMember]
        public string StartTime { get; set; }
        [DataMember]
        public string EndTime { get; set; }
        [DataMember]
        public Dictionary<string, int> lineSettings { get; set; }
        [DataMember]
        public int DivisionId { get;set; }
        [DataMember]
        public bool isQIshopclicked { get; set; }
        [DataMember]
        public int[] requiredLines { get; set; }
        [DataMember]
        public int QIDivisionId { get; set; }
        public GetTransactionWebVehicleDetailIP()
        {
            vinNo = string.Empty;
            lineId = string.Empty;
            isVehicleR0 = false;
            isExportVehicle = false;
            isVehiclePrint = false;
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
            RclInspection = 0;
            CngInspection = 0;
            XpressBay = 0;
            StartTime = string.Empty;
            EndTime = string.Empty;
            lineSettings= new Dictionary<string, int>();
            DivisionId = 0;
            isQIshopclicked = false;
            requiredLines = null;
            QIDivisionId = 0;
        }
    }
}
