using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    public class TransactionDataDumpOP : OutputDto
    {
        [DataMember]
        public List<transactiondata> transaction { get; set; }
        [DataMember]
        public List<vehiclescanDetails> vehScanList { get; set; }

        [DataMember]
        public string filePath { get; set; }

        public TransactionDataDumpOP()
        {
            transaction = new List<transactiondata>();
            vehScanList = new List<vehiclescanDetails>();
            filePath = string.Empty;
        }
    }

    public class transactiondata
    {
        public string VIN { get; set; }
        public string BODY_NO { get; set; }
        public string VEH_SUFFIX { get; set; }
        public string VEH_COLOR { get; set; }
        public string VEH_BRAND{ get; set; }
        public string VEH_DELAY_IN_DAYS { get; set; }
        public string QR_CODE_STRING { get; set; }
        public string INSPECTED_USER_ID { get; set; }
        public DateTime INSPECTED_TIME { get; set; }
        public string INSPECTED_DIVISION { get; set; }
        public string INSPECTED_DEPT { get; set; }
        public string INSPECTED_LINE { get; set; }
        public string INSPECTED_PROCESS { get; set; }
        public string DEFECT_REG_NO { get; set; }
        public string QG_CONVERTED_DEFECT_NO { get; set; }
        public string DEFECT_REG_LINE { get; set; }
        public string VEHICLE_AREA { get; set; }
        public string VEH_ZONE { get; set; }
        public string DEFECT_REGISTRATION_TYPE { get; set; }
        public string VEHICLE_ENTRY_COUNT { get; set; }
        public string INSP_CHECK_ITEM { get; set; }
        public string ABNORMAL_CONDITION { get; set; }
        public string STANDARD_CONDITION { get; set; }
        public string ACTUAL_VALUE { get; set; }
        public string UNITS { get; set; }
        public string DEFECT_PHOTO_PATH { get; set; }
        public string BASE_DEFECT_RANK { get; set; }
        public string CURRENT_DEFECT_RANK { get; set; }
        public string BASE_DEFECT_RESP { get; set; }
        public string CURRENT_DEFECT_RESP { get; set; }
        public string MFG_LINE { get; set; }
        public string MFG_PROCESS { get; set; }
        public string DEFECT_CATEGORY { get; set; }
        public string DEFECT_OFFLINE_REPAIR { get; set; }
        public string OFFLINE_REPAIR_USER_ID { get; set; }
        public string OFFLINE_REPAIR_TIME { get; set; }
        public string OFFLINE_REPAIR_LINE { get; set; }
        public string RE_INSPECTED_USER_ID { get; set; }
        public DateTime RE_INSPECTED_TIME { get; set; }
        public string RE_INSPECTED_SHIFT { get; set; }
        public string RE_INSPECTED_LINE { get; set; }
        public string REPAIRED_BY { get; set; }
        public string INSP_DECISSION { get; set; }
        public string INSPECTION_DPV_TYPE { get; set; }
        public string PLANT_DOK_STATUS { get; set; }
        public string PPO_DOK_STATUS { get; set; }
        public string EXPORT_DOK_STATUS { get; set; }
        public string DEFECT_STATUS { get; set; }
        public string REMARKS { get; set; }
        public string DEFECT_CORRECTION_TIME_IN_DAYS { get; set; }
        public string VDEM_KAKU_STATUS { get; set; }
        public string IS_REOCCURED { get; set; }
        public DateTime VEH_N0_DATE { get; set; }
        public DateTime VEH_R0_DATE { get; set; }
        public string VEH_R0_SHIFT { get; set; }
        public DateTime UPDATED_DATE { get; set; }
        public string PK_ID_VEH_DEFECT { get; set; }
        public DateTime VEH_UPDATE_ON { get; set; }
        public string VEH_PK_ID { get; set; }
        public string PK_ID_PROCESS { get; set; }

        public transactiondata()
        {
            VIN = string.Empty;
            BODY_NO = string.Empty;
            VEH_SUFFIX = string.Empty;
            VEH_COLOR = string.Empty;
            VEH_BRAND = string.Empty;
            VEH_DELAY_IN_DAYS = string.Empty;
            QR_CODE_STRING = string.Empty;
            INSPECTED_USER_ID = string.Empty;
            INSPECTED_DIVISION = string.Empty;
            INSPECTED_DEPT = string.Empty;
            INSPECTED_LINE = string.Empty;
            INSPECTED_PROCESS = string.Empty;
            DEFECT_REG_NO = string.Empty;
            QG_CONVERTED_DEFECT_NO = string.Empty;
            DEFECT_REG_LINE = string.Empty;
            VEHICLE_AREA = string.Empty;
            VEH_ZONE = string.Empty;
            DEFECT_REGISTRATION_TYPE = string.Empty;
            VEHICLE_ENTRY_COUNT = string.Empty;
            INSP_CHECK_ITEM = string.Empty;
            ABNORMAL_CONDITION = string.Empty;
            STANDARD_CONDITION = string.Empty;
            ACTUAL_VALUE = string.Empty;
            UNITS = string.Empty;
            DEFECT_PHOTO_PATH = string.Empty;
            BASE_DEFECT_RANK = string.Empty;
            BASE_DEFECT_RESP = string.Empty;
            CURRENT_DEFECT_RANK = string.Empty;
            CURRENT_DEFECT_RESP = string.Empty;
            MFG_LINE = string.Empty;
            MFG_PROCESS = string.Empty;
            DEFECT_CATEGORY = string.Empty;
            DEFECT_OFFLINE_REPAIR = string.Empty;
            OFFLINE_REPAIR_USER_ID = string.Empty;
            OFFLINE_REPAIR_TIME = string.Empty;
            OFFLINE_REPAIR_LINE = string.Empty;
            RE_INSPECTED_USER_ID = string.Empty;
            RE_INSPECTED_SHIFT = string.Empty;
            RE_INSPECTED_LINE = string.Empty;
            REPAIRED_BY = string.Empty;
            INSP_DECISSION = string.Empty;
            INSPECTION_DPV_TYPE = string.Empty;
            PLANT_DOK_STATUS = string.Empty;
            PPO_DOK_STATUS = string.Empty;
            REMARKS = string.Empty;
            DEFECT_STATUS = string.Empty;
            DEFECT_CORRECTION_TIME_IN_DAYS = string.Empty;
            VDEM_KAKU_STATUS = string.Empty;
            IS_REOCCURED = string.Empty;
            VEH_R0_SHIFT = string.Empty;
            PK_ID_VEH_DEFECT = string.Empty;
            VEH_PK_ID = string.Empty;
            PK_ID_PROCESS = string.Empty;
            EXPORT_DOK_STATUS = string.Empty;
        }
    }

    public class vehScanHistory
    {
        public string VIN { get; set; }
        public string BODY_NO { get; set; }
        public string VEH_SUFFIX { get; set; }
        public string VEH_COLOR { get; set; }
        public string QR_CODE_STRING { get; set; }
        public string SCANNED_DATE { get; set; }
        public string VEHICLE_ENTRY_COUNT { get; set; }
        public string GALC_N0_SCAN { get; set; }
        public string TRIM_INSPECTION { get; set; }
        public string XPRESS_BAY { get; set; }
        public string CNG_INSPECTION1 { get; set; }
        public string FUNCTION_INSPECTION1 { get; set; }
        public string FUNCTION_INSPECTION2 { get; set; }
        public string RCL1 { get; set; }
        public string RCL2 { get; set; }
        public string FINAL_INSPECTION { get; set; }
        public string CS_INSPECTION { get; set; }
        public string OFFLINE_INSPECTION { get; set; }
        public string KAKU_INSPECTION { get; set; }
        public string VDEM_KAKU_STATUS { get; set; }
        public string GALC_R0_SCAN { get; set; }
        public string GALC_R0_KAKU_STATUS { get; set; }
        public string PK_ID_LINE { get; set; }
        public string LINE_NAME { get; set; }
        public string LINE_CODE { get; set; }

        public string DIVISION_NAME { get; set; }

        public vehScanHistory()
        {
            VIN = string.Empty;
            BODY_NO = string.Empty;
            VEH_SUFFIX = string.Empty;
            VEH_COLOR = string.Empty;
            QR_CODE_STRING = string.Empty;
            SCANNED_DATE = string.Empty;
            VEHICLE_ENTRY_COUNT = string.Empty;
            GALC_N0_SCAN = string.Empty;
            TRIM_INSPECTION = string.Empty;
            XPRESS_BAY = string.Empty;
            CNG_INSPECTION1 = string.Empty;
            FUNCTION_INSPECTION1 = string.Empty;
            FUNCTION_INSPECTION2 = string.Empty;
            RCL1 = string.Empty;
            RCL2 = string.Empty;
            FINAL_INSPECTION = string.Empty;
            CS_INSPECTION = string.Empty;
            OFFLINE_INSPECTION = string.Empty;
            KAKU_INSPECTION = string.Empty;
            VDEM_KAKU_STATUS = string.Empty;
            GALC_R0_SCAN = string.Empty;
            GALC_R0_KAKU_STATUS = string.Empty;
            PK_ID_LINE = string.Empty;
            LINE_NAME = string.Empty;
            LINE_CODE = string.Empty;
            DIVISION_NAME= string.Empty;
        }
    }

    public class vehiclescanDetails
    {
        public string VIN { get; set; }
        public string BODY_NO { get; set; }
        public string VEH_SUFFIX { get; set; }
        public string VEH_COLOR { get; set; }
        public string QR_CODE_STRING { get; set; }
        public string VEHICLE_ENTRY_COUNT { get; set; }
        public string GALC_N0_SCAN { get; set; }
        public string TRIM_INSPECTION { get; set; }
        public string XPRESS_BAY { get; set; }
        public string CNG_INSPECTION { get; set; }
        public string FUNCTION_INSPECTION1 { get; set; }
        public string FUNCTION_INSPECTION2 { get; set; }
        public string RCL1 { get; set; }
        public string RCL2 { get; set; }
        public string FINAL_INSPECTION { get; set; }
        public string CS_INSPECTION { get; set; }
        public string OFFLINE_INSPECTION { get; set; }
        public string EXPORT_INSPECTION { get; set; }
        public string KAKU_INSPECTION { get; set; }
        public string VDEM_KAKU_STATUS { get; set; }
        public string GALC_R0_SCAN { get; set; }
        public string GALC_R0_KAKU_STATUS { get; set; }

        public vehiclescanDetails()
        {
            VIN = string.Empty;
            BODY_NO = string.Empty;
            VEH_SUFFIX = string.Empty;
            VEH_COLOR = string.Empty;
            QR_CODE_STRING = string.Empty;
            VEHICLE_ENTRY_COUNT = string.Empty;
            GALC_N0_SCAN = string.Empty;
            TRIM_INSPECTION = string.Empty;
            XPRESS_BAY = string.Empty;
            CNG_INSPECTION = string.Empty;
            FUNCTION_INSPECTION1 = string.Empty;
            FUNCTION_INSPECTION2 = string.Empty;
            RCL1 = string.Empty;
            RCL2 = string.Empty;
            FINAL_INSPECTION = string.Empty;
            CS_INSPECTION = string.Empty;
            OFFLINE_INSPECTION = string.Empty;
            EXPORT_INSPECTION = string.Empty;
            KAKU_INSPECTION = string.Empty;
            VDEM_KAKU_STATUS = string.Empty;
            GALC_R0_SCAN = string.Empty;
            GALC_R0_KAKU_STATUS = string.Empty;
        }                                                                                                                                               
    }

    public class scanHistory
    {
        public string PK_ID { get; set; }
        public string PK_ID_VEHICLE { get; set; }
        public string PK_ID_PROCESS { get; set; }
        public DateTime SCANNED_DATE { get; set; }
        public string VEHICLE_ENTRY { get; set; }
        public string ACTION_INITIATED { get; set; }
        public string LINE_CODE { get; set; }
        public string PK_ID_LINE { get; set; }
        public string VIN { get; set; }
        public string LineName { get; set; }

        public string DivisionName { get; set; }
        public string DeptName { get; set; }
        public string ScannedBy { get; set; }

        public scanHistory()
        {
            PK_ID = string.Empty;
            PK_ID_VEHICLE = string.Empty;
            PK_ID_PROCESS = string.Empty;
            SCANNED_DATE = DateTime.Now;
            VEHICLE_ENTRY = string.Empty;
            ACTION_INITIATED = string.Empty;
            LINE_CODE = string.Empty;
            PK_ID_LINE = string.Empty;
            VIN = string.Empty;
            LineName = string.Empty;
            DivisionName = string.Empty;
            DeptName = string.Empty;
            ScannedBy = string.Empty;
        }

    }

    public class brandDetails
    {
        public string PK_ID_SUFFIX { get; set; }
        public string SUFFIX_CODE { get; set; }
        public string PK_ID_KATASHIKI { get; set; }
        public string KATASHIKI_CD { get; set; }
        public string PK_ID_BRAND { get; set; }
        public string BRAND_NAME { get; set; }
        public string PK_ID_MODEL { get; set; }
        public string MODEL_NAME { get; set; }

        public brandDetails()
        {
            PK_ID_SUFFIX = string.Empty;
            SUFFIX_CODE = string.Empty;
            PK_ID_KATASHIKI = string.Empty;
            KATASHIKI_CD = string.Empty;
            PK_ID_BRAND = string.Empty;
            BRAND_NAME = string.Empty;
            PK_ID_MODEL = string.Empty;
            MODEL_NAME = string.Empty;
        }

    }

    public class shiftTiming
    {
        public string PK_ID{ get; set; }
        public string SHIFT_NAME{ get; set; }
        public TimeSpan FROM_TIME { get; set; }
        public TimeSpan TO_TIME { get; set; }

        public shiftTiming ()
        {
            PK_ID = string.Empty;
            SHIFT_NAME = string.Empty;
            FROM_TIME = DateTime.Now.TimeOfDay;
            TO_TIME = DateTime.Now.TimeOfDay;
        }

    }

    public class calender
    {
        public DateTime? FROM_DATE { get; set; }
        public DateTime? TO_DATE { get; set; }
        public string PK_ID_SHIFT_TIMING { get; set; }
        public string PK_ID_SHIFT { get; set; }
        public string SHIFT_NAME { get; set; }

        public calender ()
        {
            FROM_DATE = null; 
            TO_DATE = null;
            PK_ID_SHIFT_TIMING = string.Empty;
            PK_ID_SHIFT = string.Empty;
            SHIFT_NAME = string.Empty;
        }

    }

}
