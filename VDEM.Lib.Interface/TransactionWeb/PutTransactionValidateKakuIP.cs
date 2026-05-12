using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutTransactionValidateKakuIP : InputDto
    {
        [DataMember]
        public string vehDefectPkid { get; set; }
        [DataMember]
        public string EmailFrom { get; set; }

        [DataMember]
        public string userID { get; set; }
        [DataMember]
        public string VinNo { get; set; }


        [DataMember]
        public string UserName { get; set; }

        [DataMember]
        public string Password { get; set; }
        [DataMember]
        public string strMailPortNo { get; set; }

        [DataMember]
        public string SMTPEnableSSL { get; set; }

        [DataMember]
        public string htmlTemplate { get; set; }

        [DataMember]
        public string FILE_PATH { get; set; }

        [DataMember]
        public string StartTime { get; set; }
        [DataMember]
        public string EndTime { get; set; }

        [DataMember]
        public bool isExportVehicle { get; set; }

        [DataMember]
        public bool isCngVehicle { get; set; }
        [DataMember]
        public int PPOInspection { get; set; }
        [DataMember]
        public int CngInspection { get; set; }
        [DataMember]
        public int RclInspection { get; set; }
        [DataMember]
        public int KakuInspection { get; set; }

        [DataMember]
        public List<qHoldInspData> qholdInspData { get; set; }
        [DataMember]
        public List<int> RequiredLines { get; set; }
        [DataMember]
        public bool isExportVehicleForQHoldValidation { get; set; }
        [DataMember]
        public bool exportStatusForQHoldValidation { get; set; }
        public PutTransactionValidateKakuIP()
        {
            vehDefectPkid = string.Empty;
            isExportVehicle = false;
            isCngVehicle = false;
            PPOInspection=0; 
            KakuInspection=0;
            CngInspection = 0;
            RclInspection=0;
            userID = string.Empty;
            ipAddress = string.Empty;
            UserName = string.Empty;
            Password = string.Empty;
            strMailPortNo = string.Empty;
            SMTPEnableSSL = string.Empty;
            htmlTemplate = string.Empty;
            FILE_PATH = string.Empty;
            StartTime = string.Empty;
            EndTime = string.Empty;
            qholdInspData = new List<qHoldInspData>();
            VinNo = string.Empty;
            RequiredLines = new List<int>();
            isExportVehicleForQHoldValidation = false;
            exportStatusForQHoldValidation = false;
        }

    }
    public class qHoldInspData
    {
        public string SL_NO { get; set; }
        public string VIN { get; set; }
        public string BODY_NO { get; set; }
        public string VEH_SUFFIX { get; set; }
        public string VEH_COLOR { get; set; }
        public string VEH_BRAND { get; set; }
        public string PENDING_DECLARATION_USER_ID { get; set; }
        public DateTime PENDING_DECLARATION_TIME { get; set; }
        public string PENDING_DECLARATION_SHIFT { get; set; }
        public string INSPECTION_PENDING_DEPT { get; set; }
        public string INSPECTION_PENDING_LINE { get; set; }
        public string INSPECTION_PENDING_CHECK_TYPE { get; set; }
        public string INSPECTION_PENDING_PROCESS { get; set; }
        public string VEHICLE_AREA { get; set; }
        public string VEH_CHECK_ITEM_OR_SPEC_ITEM { get; set; }
        public string INSPECTION_PENDING_REASON { get; set; }
        public string INSPECTION_PENDING_RESP { get; set; }
        public string STANDARD_RE_INSPECTION_LOC { get; set; }
        public string RE_INSPECTED_USER_ID { get; set; }
        public DateTime RE_INSPECTED_TIME { get; set; }
        public string RE_INSPECTED_SHIFT { get; set; }
        public string RE_INSPECTED_LINE { get; set; }
        public string ACTUAL_VALUE { get; set; }
        public string RE_INSPECTION_STATUS { get; set; }
        public string IS_REOCCURED { get; set; }
        public string DECLARATION_TYPE { get; set; }
        public string PK_ID_SPEC_CHECK_ITEM_MAP { get; set; }
        public string RE_INSP_AFTER_FINAL_LINE { get; set; }
        public string PLANT_DOK_STATUS { get; set; }
        public string PPO_DOK_STATUS { get; set; }
        public string EXPORT_DOK_STATUS { get; set; }
        public string VDEM_KAKU_STATUS { get; set; }
        public DateTime VEH_UPDATE_ON { get; set; }

        public qHoldInspData()
        {
            SL_NO = string.Empty;
            VIN = string.Empty;
            BODY_NO = string.Empty;
            VEH_SUFFIX = string.Empty;
            VEH_COLOR = string.Empty;
            VEH_BRAND = string.Empty;
            PENDING_DECLARATION_USER_ID = string.Empty;
            PENDING_DECLARATION_SHIFT = string.Empty;
            INSPECTION_PENDING_DEPT = string.Empty;
            INSPECTION_PENDING_LINE = string.Empty;
            INSPECTION_PENDING_CHECK_TYPE = string.Empty;
            INSPECTION_PENDING_PROCESS = string.Empty;
            VEHICLE_AREA = string.Empty;
            VEH_CHECK_ITEM_OR_SPEC_ITEM = string.Empty;
            INSPECTION_PENDING_REASON = string.Empty;
            INSPECTION_PENDING_RESP = string.Empty;
            STANDARD_RE_INSPECTION_LOC = string.Empty;
            RE_INSPECTED_USER_ID = string.Empty;
            RE_INSPECTED_SHIFT = string.Empty;
            RE_INSPECTED_LINE = string.Empty;
            ACTUAL_VALUE = string.Empty;
            RE_INSPECTION_STATUS = string.Empty;
            IS_REOCCURED = string.Empty;
            DECLARATION_TYPE = string.Empty;
            PK_ID_SPEC_CHECK_ITEM_MAP = string.Empty;
            RE_INSP_AFTER_FINAL_LINE = string.Empty;
            PLANT_DOK_STATUS = string.Empty;
            PPO_DOK_STATUS = string.Empty;
            EXPORT_DOK_STATUS = string.Empty;
            VDEM_KAKU_STATUS = string.Empty;
        }
    }
}
