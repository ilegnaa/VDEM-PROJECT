using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    public class GetDefectDetailsOP : OutputDto
    {
        [DataMember]
        public List<defectHistoryData> defectHistoryData { get; set; }

        [DataMember]
        public List<defectHistoryDataList> defectHistoryDetail { get; set; }

        [DataMember]
            public bool isImagePresent { get; set; }

        public GetDefectDetailsOP()
        {
            defectHistoryData = new List<defectHistoryData>();
            defectHistoryDetail = new List<defectHistoryDataList>();
            isImagePresent = true;
        }
    }

    public class defectHistoryData
    {
        public string VEHICLE_ENTRY_COUNT { get; set; }
        public string DEFECT_REG_NO { get; set; }
        public string INSP_CHECK_ITEM { get; set; }
        public string ABNORMAL_CONDITION { get; set; }
        public string VEHICLE_AREA { get; set; }
        public string STANDARD_CONDITION { get; set; }
        public string DEFECT_RANK_STATUS { get; set; }
        public string CURRENT_DEFECT_RANK_STATUS { get; set; }
        public string DEFECT_RESP_STATUS { get; set; }
        public string CURRENT_DEFECT_RESP_STATUS { get; set; }
        public string DEFECT_REGISTRATION_TYPE { get; set; }
        public string DEFECT_CATEGORY { get; set; }
        public string DEFECT_PRIORITY { get; set; }
        public string INSPECTED_USER_ID { get; set; }
        public DateTime INSPECTED_TIME { get; set; }
        public string INSPECTED_DEPT { get; set; }
        public string INSPECTED_LINE { get; set; }
        public string INSPECTED_PROCESS { get; set; }
        public string STANDARD_RE_INSPECTION { get; set; }
        public string REPAIRED_BY_STATUS { get; set; }
        public string RE_INSPECTION_TM_NO { get; set; }
        public DateTime RE_INSPECTION_TIME { get; set; }
        public string RE_INSPECTION_LINE { get; set; }
        public string RE_INSPECTION_COUNT { get; set; }
        public string INSP_DECISSION { get; set; }
        public string DEFECT_STATUS { get; set; }
        public string REMARKS { get; set; }
        public string VIN { get; set; }
        public string ACTUAL_VALUE { get; set; }
        public DateTime VEH_N0_DATE { get; set; }
        public DateTime VEH_R0_DATE { get; set; }
        public string IS_IMAGE_PRESENT { get; set; }
        public string DEFECT_PHOTO_PATH { get; set; }
        public string VDH_PK_ID { get; set; }
        public string KAKU_STATUS { get; set; }
        public string TIME_TAKEN { get; set; }
        public string BODY_NO { get; set; }
        public string SUFFIX_CODE { get; set; }
        public string COLOR_CODE { get; set; }
        public string CON_DEFECT_NO { get; set; }
        public bool IsSubAssy { get; set; }
        public string SUB_ASSEMBLY_PART_NUMBER { get; set; }
        public defectHistoryData()
        {
            VEHICLE_ENTRY_COUNT = string.Empty;
            DEFECT_REG_NO = string.Empty;
            INSP_CHECK_ITEM = string.Empty;
            ABNORMAL_CONDITION = string.Empty;
            VEHICLE_AREA = string.Empty;
            STANDARD_CONDITION = string.Empty;
            DEFECT_RANK_STATUS = string.Empty;
            CURRENT_DEFECT_RANK_STATUS = string.Empty;
            DEFECT_RESP_STATUS = string.Empty;
            CURRENT_DEFECT_RESP_STATUS = string.Empty;
            DEFECT_REGISTRATION_TYPE = string.Empty;
            DEFECT_CATEGORY = string.Empty;
            DEFECT_PRIORITY = string.Empty;
            INSPECTED_USER_ID = string.Empty;
            INSPECTED_DEPT = string.Empty;
            INSPECTED_LINE = string.Empty;
            INSPECTED_PROCESS = string.Empty;
            STANDARD_RE_INSPECTION = string.Empty;
            REPAIRED_BY_STATUS = string.Empty;
            RE_INSPECTION_TM_NO= string.Empty;
            RE_INSPECTION_LINE= string.Empty;
            RE_INSPECTION_COUNT= string.Empty;
            INSP_DECISSION = string.Empty;
            DEFECT_STATUS= string.Empty;
            REMARKS = string.Empty;
            VIN = string.Empty;
            ACTUAL_VALUE = string.Empty;
            IS_IMAGE_PRESENT = string.Empty;
            DEFECT_PHOTO_PATH = string.Empty;
            VDH_PK_ID = string.Empty;
            KAKU_STATUS = string.Empty;
            TIME_TAKEN = string.Empty;
            BODY_NO = string.Empty;
            SUFFIX_CODE = string.Empty;
            COLOR_CODE = string.Empty;
            CON_DEFECT_NO = string.Empty;
            IsSubAssy = false;
            SUB_ASSEMBLY_PART_NUMBER = string.Empty;
        }
    }

    public class defectHistoryDataList
    {
        public string REINSP_DECISION { get; set; }
        public string TM_NO { get; set; }
        public string TIME { get; set; }
        public string DEFECT_RESP { get; set; }
        public string REINSPECTION_LINE { get; set; }
        public string REPAIR_BY { get; set; }
        public string ACTUAL_VALUE { get; set; }
        public string REINSP_COUNT { get; set; }
        public string REMARKS { get; set; }
        public string DIVISION_NAME { get; set; }

        public defectHistoryDataList()
        {
            REINSP_DECISION = string.Empty;
            TM_NO = string.Empty;
            TIME = string.Empty;
            DEFECT_RESP = string.Empty;
            REINSPECTION_LINE = string.Empty;
            REPAIR_BY = string.Empty;
            ACTUAL_VALUE = string.Empty;
            REINSP_COUNT = string.Empty;
            REMARKS = string.Empty;
            DIVISION_NAME = string.Empty;
        }
    }
    }
