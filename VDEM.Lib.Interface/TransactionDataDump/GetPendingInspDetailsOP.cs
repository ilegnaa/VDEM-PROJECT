using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    public class GetPendingInspDetailsOP : OutputDto
    {
        [DataMember]
        public List<pendingInspData> pendingInspData { get; set; }

        public GetPendingInspDetailsOP()
        {
            pendingInspData = new List<pendingInspData>();
        }
    }

    public class pendingInspData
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

        public pendingInspData()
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
