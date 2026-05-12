using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    public class GetPlantStockDataOP : OutputDto
    {
        [DataMember]
        public List<plantStockData> transaction { get; set; }
        [DataMember]
        public List<vehiclescanDetails> vehScanList { get; set; }
        [DataMember]
        public List<plantStockData> transactionTrialVeh { get; set; }
        [DataMember]
        public string filePath { get; set; }


        public GetPlantStockDataOP()
        {
            transaction = new List<plantStockData>();
            vehScanList = new List<vehiclescanDetails>();
            transactionTrialVeh= new List<plantStockData>();
            filePath = string.Empty;
        }
    }

    public class plantStockData
    {
        public string VIN { get; set; }
        public string BODY_NO { get; set; }
        public string VEH_SUFFIX { get; set; }
        public string VEH_COLOR { get; set; }
        public string VEH_BRAND { get; set; }
        public DateTime VEH_N0_DATE { get; set; }
        public string VEH_DELAY_IN_DAYS { get; set; }
        public string QR_CODE_STRING { get; set; }
        public string INSPECTED_USER_ID { get; set; }
        public DateTime INSPECTED_TIME { get; set; }
        public string INSPECTED_DEPT { get; set; }
        public string INSPECTED_LINE { get; set; }
        public string INSPECTED_PROCESS { get; set; }
        public string DEFECT_REG_NO { get; set; }
        public string QG_CONVERTED_DEFECT_NO { get; set; }
        public string DEFECT_REG_LINE { get; set; }
        public string INSP_CHECK_ITEM { get; set; }
        public string ABNORMAL_CONDITION { get; set; }
        public string STANDARD_CONDITION { get; set; }
        public string ACTUAL_VALUE { get; set; }
        public string CURRENT_DEFECT_RANK { get; set; }
        public string CURRENT_DEFECT_RESP { get; set; }
        public string DEFECT_CATEGORY { get; set; }
        public string INSP_DECISSION { get; set; }
        public string INSPECTION_DPV_TYPE { get; set; }
        public string PLANT_DOK_STATUS { get; set; }
        public string PPO_DOK_STATUS { get; set; }
        public string EXPORT_DOK_STATUS { get; set; }
        public string DEFECT_STATUS { get; set; }
        public string VEHICLE_LOCATION { get; set; }
        public string LOC_BAY_NUMBER { get; set; }
        public string VEHICLE_ENTRY_COUNT { get; set; }
        public string UPDATED_DATE { get; set; }
        public string IS_REOCCURED { get; set; }
        public string VDEM_KAKU_STATUS { get; set; }
        public string VEH_UPDATE_ON { get; set; }
        public string VEH_PK_ID { get; set; }

        public plantStockData()
        {
            VIN = string.Empty;
            BODY_NO = string.Empty;
            VEH_SUFFIX = string.Empty;
            VEH_COLOR = string.Empty;
            VEH_BRAND = string.Empty;
            VEH_DELAY_IN_DAYS = string.Empty;
            QR_CODE_STRING = string.Empty;
            INSPECTED_USER_ID = string.Empty;
            INSPECTED_DEPT = string.Empty;
            INSPECTED_LINE = string.Empty;
            INSPECTED_PROCESS = string.Empty;
            DEFECT_REG_NO = string.Empty;
            QG_CONVERTED_DEFECT_NO = string.Empty;
            DEFECT_REG_LINE = string.Empty;
            VEHICLE_ENTRY_COUNT = string.Empty;
            INSP_CHECK_ITEM = string.Empty;
            ABNORMAL_CONDITION = string.Empty;
            STANDARD_CONDITION = string.Empty;
            ACTUAL_VALUE = string.Empty;
            CURRENT_DEFECT_RANK = string.Empty;
            CURRENT_DEFECT_RESP = string.Empty;
            DEFECT_CATEGORY = string.Empty;
            INSP_DECISSION = string.Empty;
            INSPECTION_DPV_TYPE = string.Empty;
            PLANT_DOK_STATUS = string.Empty;
            PPO_DOK_STATUS = string.Empty;
            EXPORT_DOK_STATUS = string.Empty;
            DEFECT_STATUS = string.Empty;
            VEHICLE_LOCATION = string.Empty;
            LOC_BAY_NUMBER = string.Empty;
            UPDATED_DATE = string.Empty;
            IS_REOCCURED = string.Empty;
            VDEM_KAKU_STATUS = string.Empty;
            VEH_UPDATE_ON = string.Empty;
            VEH_PK_ID = string.Empty;

        }
    }

}
