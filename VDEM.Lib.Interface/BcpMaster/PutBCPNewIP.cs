using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.TransactionDataDump;

namespace VDEM.Lib.Interface.BcpMaster
{
    [DataContract]
    public class PutBCPNewIP : InputDto
    {
        [DataMember]
        public string lineID { get; set; }

        [DataMember]
        public string lineName { get; set; }

        [DataMember]
        public string lineCode { get; set; }

        [DataMember]
        public string vehicleID { get; set; }

        [DataMember]
        public string EmailFrom { get; set; }

        [DataMember]
        public List<decimal> processID { get; set; }

        [DataMember]
        public List<string> processName { get; set; }

        [DataMember]
        public List<decimal> remainingCount { get; set; }

        [DataMember]
        public TB_R_VEH_DEFECT_D vehDefect_D { get; set; }

        [DataMember]
        public TB_R_VEH_DEFECT_H vehDefect_H { get; set; }

        [DataMember]
        public string userID { get; set; }

        [DataMember]
        public TB_M_APP_SETTINGS codes { get; set; }

        [DataMember]
        public string BCP_CODE { get; set; }

        [DataMember]
        public string ipAddress { get; set; }

        [DataMember]
        public string UserName { get; set; }

        [DataMember]
        public string Password { get; set; }

        [DataMember]
        public string VinNo { get; set; }

        [DataMember]
        public string BodyNo { get; set; }

        [DataMember]
        public string strMailPortNo { get; set; }

        [DataMember]
        public string SMTPEnableSSL { get; set; }

        [DataMember]
        public string htmlTemplate { get; set; }

        [DataMember]
        public string VEH_COLOR { get; set; }

        [DataMember]
        public string VEH_SUFFIX { get; set; }

        [DataMember]
        public List<pendingInspData> pendingInspData { get; set; }

        [DataMember]
        public string FILE_PATH { get; set; }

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

        [DataMember]
        public int DivisionId { get; set; }

	   [DataMember]
        public string PlantCode { get; set; }

        [DataMember]
        public decimal QIdivisionId { get; set; }
        
        public PutBCPNewIP()
        {
            lineID = string.Empty;
            lineName = string.Empty;
            processID = new List<decimal>();
            processName = new List<string>();
            vehicleID = string.Empty;
            lineCode = string.Empty;
            remainingCount = new List<decimal>();
            vehDefect_D = new TB_R_VEH_DEFECT_D();
            vehDefect_H = new TB_R_VEH_DEFECT_H();
            codes = new TB_M_APP_SETTINGS();
            userID = string.Empty;
            BCP_CODE = string.Empty;
            ipAddress = string.Empty;
            UserName = string.Empty;
            Password = string.Empty;
            VinNo = string.Empty;
            BodyNo = string.Empty;
            strMailPortNo = string.Empty;
            SMTPEnableSSL = string.Empty;
            htmlTemplate = string.Empty;
            VEH_COLOR = string.Empty;
            VEH_SUFFIX = string.Empty;
            pendingInspData = new List<pendingInspData>();
            FILE_PATH = string.Empty;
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
            DivisionId = 0;
            PlantCode = string.Empty;
            QIdivisionId=0;
        }
    }
}
