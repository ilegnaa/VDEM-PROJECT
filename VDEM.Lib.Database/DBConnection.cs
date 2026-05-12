using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Configuration;
using System.Threading;
using log4net;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using Microsoft.Extensions.Configuration;
using System.Data.Common;

namespace VDEM.Lib.Database
{
    public class DBConnection
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(DBConnection));
        private SqlConnection connection;
        private SqlTransaction tr = null;
        private static DBConnection myInstance;

        public bool initialization;
        public bool busy;
        public String strErrorMessage;
        public static string _sharedfolderpath;

        //Defines all the tables and columns to be synced to mobile Dictionary<String,int> specifies<Columnname,flag whether it is file>
        public Dictionary<String, int> GetMasterTableDetails(String TableName)
        {
            Dictionary<String, int> columns = new Dictionary<String, int>();
            switch (TableName)
            {
                case "TB_M_SUFFIX_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_MODEL", 0);
                    columns.Add("PK_ID_KATASHIKI", 0);
                    columns.Add("VEHICLE_SUFFIX_CODE", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_ENGINE_TYPE", 0);
                    columns.Add("PK_ID_BRAND_NAME", 0);
                    columns.Add("PK_ID_TRANSMISSION_TYPE", 0);
                    columns.Add("PK_ID_DRIVE_TYPE", 0);
                    columns.Add("PK_ID_HANDLE_TYPE", 0);
                    columns.Add("PK_ID_FUEL_TYPE", 0);
                    columns.Add("PK_ID_GRADE_TYPE", 0);
                    columns.Add("PK_ID_DESTINATION", 0);
                    columns.Add("PK_ID_EMISSION_TYPE", 0);
                    break;
                case "TB_M_PROCESS_MASTER":
                    columns.Add("PK_ID", 0); 
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    columns.Add("PK_ID_DEPT", 0);
                    columns.Add("PK_ID_LINE", 0);
                    columns.Add("PK_ID_PITCH", 0);
                    columns.Add("PROCESS_NAME", 0);
                    columns.Add("PROCESS_CODE", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("IS_MANDATORY", 0);
                    columns.Add("PROCESS_CATEGORY", 0);
                    break;
                case "TB_M_LINE_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    columns.Add("PK_ID_DEPT", 0);
                    columns.Add("LINE_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("LINE_CODE", 0);
                    columns.Add("DISPLAY_SEQUENCE", 0);
                    columns.Add("IS_SUBLINE", 0);
                    columns.Add("MARRIAGE_CONDITION", 0);
                    columns.Add("IS_HENKATEN_MANDATORY", 0);
                    columns.Add("IS_COLOR_REQUIRED", 0);
                    break;

                case "TB_M_AREA_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("AREA_CODE", 0);
                    columns.Add("AREA_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PHOTO_PATH", 1);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_DEFECT_RANK_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("DEFECT_RANK_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("DISPLAY_SEQUENCE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_DEFECT_RESP_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("DEFECT_RESP_SHOP_CD", 0);
                    columns.Add("DEFECT_RESP_SHOP_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("DISPLAY_SEQUENCE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_DEFECT_CATAGORY_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("DEFECT_CATAGORY_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_UOM_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("UOM_CD", 0);
                    columns.Add("UOM_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_ABNORMAL_GROUP":
                    columns.Add("PK_ID", 0);
                    columns.Add("ABNORMAL_GROUP_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    /*columns.Add("PK_ID_DIVISION", 0);*/
                    break;
                case "TB_M_DIVISION_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("DIVISION_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("DIVISION_CODE", 0);
                    columns.Add("PK_ID_DEFECT_RESP_SHOP", 0);
                    break;
                case "TB_M_ABNORMAL_CONDITION":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_GROUP", 0);
                    columns.Add("ABNORMAL_CONDITION_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    //columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_SPEC_CHECKLIST_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_DEPARTMENT", 0);
                    columns.Add("SPEC_CHECK_ITEM_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("GALC_FLAG", 0);
                    columns.Add("GALC_STD_FIELD", 0);
                    columns.Add("GALC_IS_MULTIPLE", 0);
                    columns.Add("PART_SCAN_FLAG", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_SPEC_CONDITION":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_SPEC_CHECKITEM", 0);
                    columns.Add("SPEC_CONDITION", 0);
                    columns.Add("PHOTO_PATH", 1);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("DISPLAY_SEQUENCE", 0);
                    columns.Add("STANDARD_CONDITION", 0);
                    columns.Add("STD_CONDITION_RANGE", 0);
                    columns.Add("STD_COND_RANGE_1", 0);
                    columns.Add("STD_COND_RANGE_2", 0);
                    columns.Add("CONDITION", 0);
                    columns.Add("COND_1", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    //columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_SPEC_CHECKLIST_MAPPING":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PROCESS", 0);
                    columns.Add("PK_ID_MODEL", 0);
                    columns.Add("PK_ID_KATASHIKI", 0);
                    columns.Add("PK_ID_SUFFIX", 0);
                    columns.Add("PK_ID_COLOR", 0);
                    columns.Add("PK_ID_SPEC_CHECK_ITEM", 0);
                    columns.Add("SPEC_CHECK_ITEM_SEQUENCE", 0);
                    columns.Add("PK_ID_STANDARD_SPEC", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_MANUAL", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    columns.Add("START_SCHEDULE_PK_ID", 0);
                    columns.Add("END_SCHEDULE_PK_ID", 0);
                    columns.Add("MODIFIED_DESCRIPTION", 0);
                    break;
                case "TB_M_INSP_CHECKITEM":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_DEPARTMENT", 0);
                    columns.Add("PK_ID_VEHICLE_AREA", 0);
                    columns.Add("PK_ID_DEFECT_PRIORITY", 0);
                    columns.Add("VEHICLE_INSPECTION_CHECK_ITEM", 0);
                    columns.Add("PHOTO_PATH", 1);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("IS_PHOTOGRID", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_INSP_CHKITEM_GRP_MAPPING":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_INSP_CHEKITEM", 0);
                    columns.Add("PK_ID_ABNORMAL_GROUP", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                case "TB_M_CHKITEM_GR_ABNORML_CON_MAP":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_INSP_CHEKITEM", 0);
                    columns.Add("PK_ID_ABNORMAL_GROUP", 0);
                    columns.Add("PK_ID_ABNORMAL_CONDITION", 0);
                    columns.Add("MIN_TOLERANCE_VALUE", 0);
                    columns.Add("MAX_TOLERANCE_VALUE", 0);
                    columns.Add("PK_ID_UOM", 0);
                    columns.Add("IS_QUANTIFY_STANDARD", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("DISPLAY_SEQUENCE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_MODEL_COLOR":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_SUFFIX", 0);
                    columns.Add("VEHICLE_COLOR_CODE", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                case "TB_M_CHECK_ITEM_SFX_PR_MAP":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PROCESS", 0);
                    columns.Add("PK_ID_MODEL", 0);
                    columns.Add("PK_ID_KATASHIKI", 0);
                    columns.Add("PK_ID_SUFFIX", 0);
                    columns.Add("PK_ID_COLOR", 0);
                    columns.Add("PK_ID_AREA", 0);
                    columns.Add("AREA_SEQUENCE", 0);
                    columns.Add("PK_ID_INSP_CHECK_ITEM", 0);
                    columns.Add("INSP_CHECK_ITEM_SEQUENCE", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_MANUAL", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    columns.Add("START_SCHEDULE_PK_ID", 0);
                    columns.Add("END_SCHEDULE_PK_ID", 0);
                    columns.Add("MODIFIED_DESCRIPTION", 0);
                    break;
                case "TB_M_REASON_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("REASON", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_DEFECT_PRIORITY_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("DEFECT_PRIORITY_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("DISPLAY_SEQUENCE", 0);
                    columns.Add("PHOTO_PATH", 1);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_AREA_MAIN":
                    columns.Add("PK_ID", 0);
                    columns.Add("AREA_MAIN_CODE", 0);
                    columns.Add("AREA_MAIN_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    //columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_MANUAL_SFX_MAP":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_SUFFIX", 0);
                    columns.Add("VEHICLE_MANUAL_CODE", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                case "TB_M_INSP_CHECKITEM_PHOTOGRID":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_CHECKITEM", 0);
                    columns.Add("PK_ID_ZONE", 0);
                    columns.Add("ROW_SEQUENCE", 0);
                    columns.Add("ROW_RATIO", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_ZONE_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("ZONE_CODE", 0);
                    columns.Add("ZONE_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_LOCATION_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("LOCATION_CODE", 0);
                    columns.Add("LOCATION_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_SPECITEM_FAMILY":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_MODEL", 0);
                    columns.Add("PK_ID_SPECITEM", 0);
                    columns.Add("FAMILY_NAME", 0);
                    columns.Add("SUFFIX_NAME", 0);
                    columns.Add("BASE_VALUE", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    break;
                case "TB_M_GROUP_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    columns.Add("PK_ID_DEPT", 0);
                    columns.Add("PK_ID_LINE", 0);
                    columns.Add("GROUP_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("GROUP_CODE", 0);
                    break;
                case "TB_M_PROCESS_GROUP_MAP":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    columns.Add("PK_ID_DEPT", 0);
                    columns.Add("PK_ID_LINE", 0);
                    columns.Add("PK_ID_PROCESS", 0);
                    columns.Add("PK_ID_GROUP", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;

                case "TB_M_RABBITCHASE_FAMILY":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    columns.Add("PK_ID_DEPARTMENT", 0);
                    columns.Add("PK_ID_LINE", 0);
                    columns.Add("PK_ID_PROCESS", 0);
                    columns.Add("FAMILY_NAME", 0);
                    columns.Add("PROCESS_ORDER", 0);
                    columns.Add("SL_NO", 0);
                    columns.Add("IS_ACTIVE", 0);

                    break;
                case "TB_M_HENKATHEN_CONDITION":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_HENKATHEN_CATEGORY", 0);
                    columns.Add("HENKATHEN_CONDITION_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;

                case "TB_M_DEFINED_HENKATHEN":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    columns.Add("PK_ID_HENKATHEN_CATEGORY", 0);
                    columns.Add("PK_ID_HENKATHEN_CONDITION", 0);
                    columns.Add("DEFINED_HENKATHEN_NAME", 0);
                    columns.Add("HENKATHEN_DESCRIPTION", 0);
                    columns.Add("PHOTO_PATH", 1);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("IS_MOBILE_STATUS", 0);
                    break;
                case "TB_M_SCHEDULE":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);
                    columns.Add("PK_ID_MODEL", 0);
                    columns.Add("PK_ID_PROCESS", 0);
                    columns.Add("SCHEDULE_YEAR", 0);
                    columns.Add("SCHEDULE_DESCRIPTION", 0);
                    columns.Add("SCHEDULE_IMPLIMENT_DATE", 0);
                    columns.Add("SCHEDULE_IMPLIMENT_TIME", 0);
                    columns.Add("PK_ID_VEHICLE", 0);
                    columns.Add("PK_ID_SUBASSY", 0);
                    columns.Add("MOBILE_SYNCH_DATETIME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                case "TB_M_MODEL_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("MODEL_CODE", 0);
                    columns.Add("MODEL_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                case "TB_M_BRAND_NAME":
                    columns.Add("PK_ID", 0);
                    columns.Add("BRAND_CODE", 0);
                    columns.Add("BRAND_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_DESTINATION":
                    columns.Add("PK_ID", 0);
                    columns.Add("DESTINATION_CODE", 0);
                    columns.Add("DESTINATION_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_DRIVE_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("DRIVE_CODE", 0);
                    columns.Add("DRIVE_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_EMISSION_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("EMISSION_CODE", 0);
                    columns.Add("EMISSION_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_ENGINE_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("ENGINE_CODE", 0);
                    columns.Add("ENGINE_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_SUB_ASSEMBLY_PART_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_DIVISION", 0);

                    columns.Add("SUB_ASSEMBLY_PART_NAME", 0);
                    columns.Add("PK_ID_LINE_MASTER", 0);
                    columns.Add("PK_ID_PROCESS_MASTER", 0);
                    columns.Add("MARRIAGE_DISPLAY_ORDER", 0);
                    columns.Add("PHOTO_PATH", 1);
                    columns.Add("QR_CODE", 0);

                    columns.Add("SUFFIX_FROM", 0);
                    columns.Add("SUFFIX_TO", 0);
                    columns.Add("COLOR_FROM", 0);
                    columns.Add("COLOR_TO", 0);
                    columns.Add("SUBASSPARTNO_FROM", 0);
                    columns.Add("SUBASSPARTNO_TO", 0);
                    columns.Add("SUFFIX_LENGTH", 0);
                    columns.Add("COLOR_LENGTH", 0);
                    columns.Add("SUBASSPARTNO_LENGTH", 0);
                    columns.Add("PK_ID_MODEL", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_LINE", 0);
                    columns.Add("QRCODE_LENGTH", 0);
                    columns.Add("KATASHIKI_FROM", 0);
                    columns.Add("KATASHIKI_TO", 0);
                    columns.Add("KATASHIKI_LENGTH", 0);

                    break;

                case "TB_M_KATASHIKI_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    columns.Add("PK_ID_MODEL", 0);
                    columns.Add("KATASHIKI_CD", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                
                case "TB_M_SUB_ASSEMBLY_SFX_MAP":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_SUB_ASSEMBLY", 0);
                    columns.Add("PK_ID_MODEL", 0);
                    columns.Add("PK_ID_SUFFIX", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;

                case "TB_M_TRANSMISSION_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("TRANSMISSION_CODE", 0);
                    columns.Add("TRANSMISSION_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_FUEL_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("FUEL_CODE", 0);
                    columns.Add("FUEL_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_HANDLE_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("HANDLE_CODE", 0);
                    columns.Add("HANDLE_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_GRADE_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("GRADE_CODE", 0);
                    columns.Add("GRADE_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_PLANT", 0);
                    break;
                case "TB_M_LINE_PITCH_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_LINE", 0);
                    columns.Add("PITCH_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                //case "TB_M_LINE_SFX_MAP":
                //    columns.Add("PK_ID", 0);
                //    columns.Add("PK_ID_LINE", 0);
                //    columns.Add("SUFFIX_STR", 0);
                //    columns.Add("IS_ACTIVE", 0);
                //    columns.Add("PK_ID_MODEL", 0);
                //    break;
            }
            return columns;
        }


        //Defines all the tables and columns to be synced to mobile Dictionary<String,int> specifies<Columnname,flag whether it is file>
        public Dictionary<String, int> GetMasterTableDetailsForVLT(String TableName)
        {
            Dictionary<String, int> columns = new Dictionary<String, int>();
            switch (TableName)
            {
                case "TB_M_ENGINE_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("ENGINE_CODE", 0);
                    columns.Add("ENGINE_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                case "TB_M_GRADE_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("GRADE_CODE", 0);
                    columns.Add("GRADE_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                //case "TB_M_KATASHIKI_MASTER":
                //    columns.Add("PK_ID", 0);
                //    columns.Add("PK_ID_PLANT", 0);
                //    columns.Add("PK_ID_ENGINE_TYPE", 0);
                //    columns.Add("PK_ID_GRADE_TYPE", 0);
                //    columns.Add("IS_ACTIVE", 0);
                //    break;
                case "TB_M_LOCATION_TYPE":
                    columns.Add("PK_ID", 0);
                    columns.Add("LOCATION_CODE", 0);
                    columns.Add("LOCATION_NAME", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                case "TB_M_MANUAL_SFX_MAP":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_SUFFIX", 0);
                    columns.Add("VEHICLE_MANUAL_CODE", 0);
                    columns.Add("IS_ACTIVE", 0);
                    break;
                case "TB_M_SUFFIX_MASTER":
                    columns.Add("PK_ID", 0);
                    columns.Add("PK_ID_MODEL", 0);
                    //columns.Add("PK_ID_KATASHIKI", 0);
                    columns.Add("VEHICLE_SUFFIX_CODE", 0);
                    columns.Add("IS_ACTIVE", 0);
                    columns.Add("PK_ID_ENGINE_TYPE", 0);
                    columns.Add("PK_ID_GRADE_TYPE", 0);
                    break;
            }
            return columns;
        }
        //Constructor
        public DBConnection()
        {
            initialization = false;
            busy = false;
            strErrorMessage = "";
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["VDEM"].ConnectionString;
            Initialize(connectionString);
        }
        static DBConnection()
        {

        }

        public static void InitializeSharedFolderPath(IConfiguration configuration)
        {
            if (string.IsNullOrEmpty(_sharedfolderpath))
            {
                _sharedfolderpath = configuration["SharedFolderPath"];
                if (string.IsNullOrEmpty(_sharedfolderpath))
                {
                    throw new Exception("Please check appsettings.json for shared folder path.");
                }
            }
        }
        //Constructor
        public DBConnection(String strConnectionString)
        {
            strErrorMessage = "";
            Initialize(strConnectionString);
        }

        public static DBConnection getInstance(String ConnectionString)
        {
            if (myInstance == null)
            {
                myInstance = new DBConnection(ConnectionString);
            }
            return myInstance;
        }

        //Code for private Funcitons......
        private void Initialize(string connectionString)
        {
            try
            {
                connection = new SqlConnection(connectionString);
            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                connection = null;
                initialization = false;
                log.Error("DBConnection.Initialize() " + strErrorMessage);
                return;
            }
            initialization = true;
        }

        public bool OpenConnection(ref String strErrorMessage)
        {
            try
            {
                if (connection.State != System.Data.ConnectionState.Open)
                {
                    connection.Open();
                }
            }
            catch (SqlException ex)
            {
                //When handling errors, you can your application's response based 
                //on the error number.
                //The two most common error numbers when connecting are as follows:
                //0: Cannot connect to server.
                //1045: Invalid user name and/or password.
                switch (ex.Number)
                {
                    case 0:
                        strErrorMessage = "Cannot connect to server.  Contact administrator";
                        break;
                    case 1045:
                        strErrorMessage = "Invalid username/password, please try again";
                        break;
                    default:
                        strErrorMessage = ex.Message;
                        break;
                }
                log.Error("DBConnection.OpenConnection() " + strErrorMessage);

                return false;
            }
            strErrorMessage = "";
            return true;
        }

        public bool CloseConnection(ref String strErrorMessage)
        {
            try
            {
                connection.Close();
                return true;
            }
            catch (SqlException ex)
            {
                strErrorMessage = ex.Message;
                log.Error("DBConnection.OpenConnection() " + strErrorMessage);
                return false;
            }
        }

        public void BeginTransaction()
        {
            tr = connection.BeginTransaction();
        }

        public void CommitTransaction()
        {
            if (tr != null)
            {
                tr.Commit();
            }
        }
        public void RollBackTransaction()
        {
            if (tr != null)
            {
                tr.Rollback();
            }
        }

        private void TrimAndOr(String strAndOr, ref String strQueryCondition)
        {
            if (strAndOr == "or")
            {
                strQueryCondition = strQueryCondition.TrimEnd(' ');
                strQueryCondition = strQueryCondition.TrimEnd('r');
                strQueryCondition = strQueryCondition.TrimEnd('o');
                strQueryCondition = strQueryCondition.TrimEnd(' ');
            }

            if (strAndOr == "and")
            {
                strQueryCondition = strQueryCondition.TrimEnd(' ');
                strQueryCondition = strQueryCondition.TrimEnd('d');
                strQueryCondition = strQueryCondition.TrimEnd('n');
                strQueryCondition = strQueryCondition.TrimEnd('a');
                strQueryCondition = strQueryCondition.TrimEnd(' ');
            }
        }

        private int Insert<T>(ref String strErrorMessage, ref T dataRow)
        {
            Type mTableName = typeof(T);
            String strTableName = mTableName.Name;  //mTableName.GetType().Name;
            Dictionary<String, int> DictSyncColumns = new Dictionary<String, int>();
            Dictionary<String, int> DictSyncColumnsForVLT = new Dictionary<String, int>();
            String strCommandText = "INSERT INTO " + strTableName + " VALUES(";

            //strings used to createLogQuery
            String strCommandTextForLog = " VALUES(";
            String filePathForMasterSync = String.Empty;
            String createdByForSync = String.Empty;
            String userPlantCode = String.Empty;
            int? userDivisionId = null;
            int? START_SCHEDULE_PK_ID = null;
            List<string> syncColumns = new List<string>();

            String strCommandTextForLogVLT = " VALUES(";
            String filePathForMasterSyncVLT = String.Empty;
            String createdByForSyncVLT = String.Empty;
            List<string> syncColumnsForVLT = new List<string>();

            DictSyncColumns = GetMasterTableDetails(strTableName);
            DictSyncColumnsForVLT = GetMasterTableDetailsForVLT(strTableName);

            MemberInfo[] arrMemberInfo;
            arrMemberInfo = mTableName.GetMembers();

            // Prepare Command Text names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        if (strColumnName == "PK_ID")
                        {
                            if (DictSyncColumns.ContainsKey(strColumnName))
                            {
                                strCommandTextForLog = strCommandTextForLog + "@" + strColumnName + ", ";
                                syncColumns.Add(strColumnName);
                            }
                            if (DictSyncColumnsForVLT.ContainsKey(strColumnName))
                            {
                                strCommandTextForLogVLT = strCommandTextForLogVLT + "@" + strColumnName + ", ";
                                syncColumnsForVLT.Add(strColumnName);
                            }
                            continue;
                        }
                        strCommandText = strCommandText + "@" + strColumnName + ", ";
                        if (DictSyncColumns.ContainsKey(strColumnName))
                        {
                            strCommandTextForLog = strCommandTextForLog + "@" + strColumnName + ", ";
                            syncColumns.Add(strColumnName);
                        }
                        if (DictSyncColumnsForVLT.ContainsKey(strColumnName))
                        {
                            strCommandTextForLogVLT = strCommandTextForLogVLT + "@" + strColumnName + ", ";
                            syncColumnsForVLT.Add(strColumnName);
                        }

                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.Insert() " + strCommandText);
                        log.Error("DBConnection.Insert() " + strErrorMessage);
                        return -1;
                    }
                }
            }

            strCommandText = strCommandText.TrimEnd(' ');
            strCommandText = strCommandText.TrimEnd(',');
            strCommandText = strCommandText + ");";

            strCommandText = strCommandText + " ;SELECT @@IDENTITY;";
            SqlCommand cmd = new SqlCommand(strCommandText);
            cmd.Connection = connection;

            strCommandTextForLog = strCommandTextForLog.TrimEnd(' ');
            strCommandTextForLog = strCommandTextForLog.TrimEnd(',');
            strCommandTextForLog = strCommandTextForLog + ");";
            strCommandTextForLog = "INSERT INTO " + strTableName + "(" + string.Join(",", syncColumns) + ")" + strCommandTextForLog;

            SqlCommand cmdForLog = new SqlCommand(strCommandTextForLog);
            cmdForLog.Connection = connection;

            strCommandTextForLogVLT = strCommandTextForLogVLT.TrimEnd(' ');
            strCommandTextForLogVLT = strCommandTextForLogVLT.TrimEnd(',');
            strCommandTextForLogVLT = strCommandTextForLogVLT + ");";
            strCommandTextForLogVLT = "INSERT INTO " + strTableName + "(" + string.Join(",", syncColumnsForVLT) + ")" + strCommandTextForLogVLT;

            SqlCommand cmdForLogVLT = new SqlCommand(strCommandTextForLogVLT);
            cmdForLogVLT.Connection = connection;

            // AssignValues names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        if (strColumnName == "PK_ID")
                        {
                            continue;
                        }

                        var property = dataRow.GetType().GetProperty(strColumnName);
                        var value = property.GetValue(dataRow);
                        if (value == null)
                        {
                            value = DBNull.Value;
                        }
                        cmd.Parameters.AddWithValue("@" + strColumnName, value);
                        if (DictSyncColumns.ContainsKey(strColumnName))
                        {
                            cmdForLog.Parameters.AddWithValue("@" + strColumnName, value);
                            if (DictSyncColumns[strColumnName] == 1)
                                filePathForMasterSync = value.ToString();
                        }
                        if (DictSyncColumnsForVLT.ContainsKey(strColumnName))
                        {
                            cmdForLogVLT.Parameters.AddWithValue("@" + strColumnName, value);
                            if (DictSyncColumnsForVLT[strColumnName] == 1)
                                filePathForMasterSyncVLT = value.ToString();
                        }
                        if (strColumnName == "CREATED_BY")
                        {
                            createdByForSync = value.ToString();
                            createdByForSyncVLT = value.ToString();
                        }

                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.Insert() " + strCommandText);
                        log.Error("DBConnection.Insert() " + strErrorMessage);
                        return -1;
                    }
                }
            }

            int rc = -1;
            decimal Newvalue;
            try
            {
                //rc = cmd.ExecuteNonQuery();
                Newvalue = (decimal)cmd.ExecuteScalar();
                rc = 0;
            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                return -1;
            }

            //String strWhereCondition = " ORDER BY PK_ID DESC";
            String strWhereCondition = " WHERE PK_ID = " + Newvalue;
            rc = Select_ForSave(ref strErrorMessage, strWhereCondition, ref dataRow);

            if (DictSyncColumns.Count > 0)
            {
                String filePath = String.Empty;
                String imageContent = String.Empty;
                String sError = String.Empty;
                String modification = String.Empty;
                strCommandTextForLog = GetGeneratedSQL(cmdForLog);

                //var Newproperty = dataRow.GetType().GetProperty("PK_ID");
                //var Newvalue = Newproperty.GetValue(dataRow);
                strCommandTextForLog = strCommandTextForLog.Replace("@PK_ID", Newvalue.ToString());
                userPlantCode = GetUserPlantDetails(strTableName, Convert.ToDecimal(Newvalue));
                userDivisionId = GetUserDivisionDetails(strTableName, Convert.ToDecimal(Newvalue));
                START_SCHEDULE_PK_ID = GetScheduleId(strTableName, Convert.ToDecimal(Newvalue),"Insert", ref modification);

                if (DictSyncColumns.ContainsValue(1))
                {
                    filePath = AppDomain.CurrentDomain.BaseDirectory;
                    filePath = filePath.Substring(0, filePath.LastIndexOf(@"\"));
                    filePath = filePathForMasterSync;
                    if (!string.IsNullOrWhiteSpace(filePath))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(filePath);

                        // Check if file is there  
                        if (syncFile.Exists)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(filePath);
                            imageContent = Convert.ToBase64String(filebyteArr);
                        }
                        else
                        {
                            imageContent = "";
                        }
                    }
                    else
                    {
                        imageContent = "";
                    }

                }
                if (!string.IsNullOrWhiteSpace(filePathForMasterSync))
                {
                    if (filePathForMasterSync.Contains(_sharedfolderpath))
                    {
                        filePathForMasterSync = filePathForMasterSync.Replace(_sharedfolderpath, "");
                    }
                }
                TB_M_PROCESS_MASTER_SYNC tmpProcessItem = new TB_M_PROCESS_MASTER_SYNC();

                if (!string.IsNullOrWhiteSpace(strCommandTextForLog))
                {
                    if (strCommandTextForLog.Contains(_sharedfolderpath))
                    {
                        strCommandTextForLog = strCommandTextForLog.Replace(_sharedfolderpath, "");
                    }
                }
                tmpProcessItem.QUERY_STRING = strCommandTextForLog;
                tmpProcessItem.TABLE_NAME = strTableName;
                tmpProcessItem.IMAGE_CONTENT = imageContent;
                tmpProcessItem.FILE_PATH = filePathForMasterSync;
                tmpProcessItem.ID = Convert.ToDecimal(Newvalue);
                tmpProcessItem.PLANT_CD = userPlantCode;
                tmpProcessItem.GROUP_ID = "";
                tmpProcessItem.PK_ID_DIVISION = userDivisionId;
                tmpProcessItem.SCHEDULE_PK_ID = START_SCHEDULE_PK_ID==0?null: START_SCHEDULE_PK_ID;
                tmpProcessItem.MODIFIED_FLAG = modification;
                Save(ref sError, ref tmpProcessItem);
            }
            if (DictSyncColumnsForVLT.Count > 0)
            {
                String filePath = String.Empty;
                String imageContent = String.Empty;
                String sError = String.Empty;
                strCommandTextForLogVLT = GetGeneratedSQL(cmdForLogVLT);

                //var Newproperty = dataRow.GetType().GetProperty("PK_ID");
                //var Newvalue = Newproperty.GetValue(dataRow);
                strCommandTextForLogVLT = strCommandTextForLogVLT.Replace("@PK_ID", Newvalue.ToString());
                userPlantCode = GetUserPlantDetails(strTableName, Convert.ToDecimal(Newvalue));
                userDivisionId = GetUserDivisionDetails(strTableName, Convert.ToDecimal(Newvalue));

                if (DictSyncColumnsForVLT.ContainsValue(1))
                {
                    filePath = AppDomain.CurrentDomain.BaseDirectory;
                    filePath = filePath.Substring(0, filePath.LastIndexOf(@"\"));
                    filePath = filePathForMasterSync;
                    if (!string.IsNullOrWhiteSpace(filePath))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(filePath);

                        // Check if file is there  
                        if (syncFile.Exists)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(filePath);
                            imageContent = Convert.ToBase64String(filebyteArr);
                        }
                        else
                        {
                            imageContent = "";
                        }
                    }
                    else
                    {
                        imageContent = "";
                    }
                }
                if (!string.IsNullOrWhiteSpace(filePathForMasterSync))
                {
                    if (filePathForMasterSync.Contains(_sharedfolderpath))
                    {
                        filePathForMasterSync = filePathForMasterSync.Replace(_sharedfolderpath, "");
                    }
                }
                TB_M_PROCESS_MASTER_SYNC_VLT tmpProcessItem = new TB_M_PROCESS_MASTER_SYNC_VLT();

                if (!string.IsNullOrWhiteSpace(strCommandTextForLogVLT))
                {
                    if (strCommandTextForLogVLT.Contains(_sharedfolderpath))
                    {
                        strCommandTextForLogVLT = strCommandTextForLogVLT.Replace(_sharedfolderpath, "");
                    }
                }
                tmpProcessItem.QUERY_STRING = strCommandTextForLogVLT;
                tmpProcessItem.TABLE_NAME = strTableName;
                tmpProcessItem.IMAGE_CONTENT = imageContent;
                tmpProcessItem.FILE_PATH = filePathForMasterSync;
                tmpProcessItem.ID = Convert.ToDecimal(Newvalue);
                tmpProcessItem.PLANT_CD = userPlantCode;
                tmpProcessItem.GROUP_ID = "";
                tmpProcessItem.PK_ID_DIVISION = userDivisionId;
                Save(ref sError, ref tmpProcessItem);
            }
            return rc;
        }


        private int Update<T>(ref String strErrorMessage, ref T dataRow)
        {
            Type mTableName = typeof(T);
            String strTableName = mTableName.Name;  //mTableName.GetType().Name;
            String strCommandText = "UPDATE " + strTableName + " SET ";
            String strCommandTextForLog = "UPDATE " + strTableName + " SET ";
            String strCommandTextForLogVLT = "UPDATE " + strTableName + " SET ";
            Dictionary<String, int> DictSyncColumns = new Dictionary<String, int>();
            Dictionary<String, int> DictSyncColumnsVLT = new Dictionary<String, int>();
            int InsertFlag = 0;
            String filePathForMasterSync = String.Empty;
            String createdByForSync = String.Empty;
            String userPlantCode = String.Empty;
            int? userDivisionId = null;
            int? START_SCHEDULE_PK_ID = null;

            DictSyncColumns = GetMasterTableDetails(strTableName);
            DictSyncColumnsVLT = GetMasterTableDetailsForVLT(strTableName);

            MemberInfo[] arrMemberInfo;
            arrMemberInfo = dataRow.GetType().GetMembers();

            // Prepare Command Text names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        if (strColumnName != "PK_ID")
                        {
                            strCommandText = strCommandText + strColumnName + " = @" + strColumnName + ", ";
                            if (DictSyncColumns.ContainsKey(strColumnName))
                                strCommandTextForLog = strCommandTextForLog + strColumnName + " = @" + strColumnName + ", ";
                            if (DictSyncColumnsVLT.ContainsKey(strColumnName))
                                strCommandTextForLogVLT = strCommandTextForLogVLT + strColumnName + " = @" + strColumnName + ", ";
                            var property = dataRow.GetType().GetProperty(strColumnName);
                        }
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.Update() " + strCommandText);
                        log.Error("DBConnection.Update() " + strErrorMessage);
                        return -1;
                    }
                }
            }

            strCommandText = strCommandText.TrimEnd(' ');
            strCommandText = strCommandText.TrimEnd(',');
            strCommandText = strCommandText + " WHERE PK_ID = @PK_ID;";

            strCommandTextForLog = strCommandTextForLog.TrimEnd(' ');
            strCommandTextForLog = strCommandTextForLog.TrimEnd(',');
            strCommandTextForLog = strCommandTextForLog + " WHERE PK_ID = @PK_ID";

            strCommandTextForLogVLT = strCommandTextForLogVLT.TrimEnd(' ');
            strCommandTextForLogVLT = strCommandTextForLogVLT.TrimEnd(',');
            strCommandTextForLogVLT = strCommandTextForLogVLT + " WHERE PK_ID = @PK_ID";





            SqlCommand cmd = new SqlCommand(strCommandText);
            cmd.Connection = connection;

            SqlCommand cmdForLog = new SqlCommand(strCommandTextForLog);
            cmdForLog.Connection = connection;

            SqlCommand cmdForLogVLT = new SqlCommand(strCommandTextForLogVLT);
            cmdForLogVLT.Connection = connection;

            // AssignValues names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        var property = dataRow.GetType().GetProperty(strColumnName);
                        var value = property.GetValue(dataRow);
                        if (value == null)
                        {
                            value = DBNull.Value;
                        }
                        cmd.Parameters.AddWithValue("@" + strColumnName, value);
                        if (DictSyncColumns.ContainsKey(strColumnName))
                        {
                            cmdForLog.Parameters.AddWithValue("@" + strColumnName, value);
                            if (DictSyncColumns[strColumnName] == 1)
                                filePathForMasterSync = value.ToString();
                        }
                        if (DictSyncColumnsVLT.ContainsKey(strColumnName))
                        {
                            cmdForLogVLT.Parameters.AddWithValue("@" + strColumnName, value);
                            if (DictSyncColumnsVLT[strColumnName] == 1)
                                filePathForMasterSync = value.ToString();
                        }
                        if (strColumnName == "CREATED_BY")
                        {
                            createdByForSync = value.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.Update() " + strCommandText);
                        log.Error("DBConnection.Update() " + strErrorMessage);

                        return -1;
                    }
                }
            }
            if (DictSyncColumns.Count > 0)
            {
                //Replace the generated query with its actual values
                String whereCondition = String.Empty;
                int startIndex = 0;
                int lastIndex = 0;
                String strErrMsg = String.Empty;
                DataTable oDtMasterData = new DataTable();

                strCommandTextForLog = GetGeneratedSQL(cmdForLog);

                whereCondition = strCommandTextForLog.Replace("UPDATE " + strTableName + " SET ", "");
                startIndex = whereCondition.IndexOf("WHERE");
                lastIndex = whereCondition.Length - startIndex;
                string preExistWHereCondition = whereCondition.Substring(startIndex, lastIndex);
                whereCondition = whereCondition.Replace(preExistWHereCondition, "");
                string[] SplitCondition = whereCondition.Split(",");
                String strQuery = "SELECT * FROM " + strTableName + " " + preExistWHereCondition;
                foreach (string str in SplitCondition)
                {
                    strQuery += " AND " + str;
                }
                int iResult = ExecuteSql(ref strErrMsg, strQuery, ref oDtMasterData);
                if (oDtMasterData != null && oDtMasterData.Rows.Count > 0 && !DictSyncColumns.ContainsValue(1))
                {
                    //This flag is used is used to check whether the syncing columns have any changes in this updation.
                    InsertFlag = -1;
                }
            }

            if (DictSyncColumnsVLT.Count > 0)
            {
                //Replace the generated query with its actual values
                String whereCondition = String.Empty;
                int startIndex = 0;
                int lastIndex = 0;
                String strErrMsg = String.Empty;
                DataTable oDtMasterData = new DataTable();

                strCommandTextForLogVLT = GetGeneratedSQL(cmdForLogVLT);

                whereCondition = strCommandTextForLogVLT.Replace("UPDATE " + strTableName + " SET ", "");
                startIndex = whereCondition.IndexOf("WHERE");
                lastIndex = whereCondition.Length - startIndex;
                string preExistWHereCondition = whereCondition.Substring(startIndex, lastIndex);
                whereCondition = whereCondition.Replace(preExistWHereCondition, "");
                string[] SplitCondition = whereCondition.Split(",");
                String strQuery = "SELECT * FROM " + strTableName + " " + preExistWHereCondition;
                foreach (string str in SplitCondition)
                {
                    strQuery += " AND " + str;
                }
                int iResult = ExecuteSql(ref strErrMsg, strQuery, ref oDtMasterData);
                if (oDtMasterData != null && oDtMasterData.Rows.Count > 0 && !DictSyncColumns.ContainsValue(1))
                {
                    //This flag is used is used to check whether the syncing columns have any changes in this updation.
                    InsertFlag = -1;
                }
            }

            int rc;
            try
            {
                rc = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                log.Error("DBConnection.Update() " + strCommandText);
                log.Error("DBConnection.Update() " + strErrorMessage);
                return -1;
            }
            if (DictSyncColumns.Count > 0 && InsertFlag >= 0)
            {
                string sError = string.Empty;
                String filePath = String.Empty;
                String imageContent = String.Empty;
                String modification = String.Empty;

                var Newproperty = dataRow.GetType().GetProperty("PK_ID");
                var Newvalue = Newproperty.GetValue(dataRow);
                userPlantCode = GetUserPlantDetails(strTableName, Convert.ToDecimal(Newvalue));
                userDivisionId = GetUserDivisionDetails(strTableName, Convert.ToDecimal(Newvalue));
                START_SCHEDULE_PK_ID = GetScheduleId(strTableName, Convert.ToDecimal(Newvalue),"Update", ref modification);

                if (DictSyncColumns.ContainsValue(1))
                {
                    filePath = AppDomain.CurrentDomain.BaseDirectory;
                    filePath = filePath.Substring(0, filePath.LastIndexOf(@"\"));
                    filePath = filePathForMasterSync;
                    if (!string.IsNullOrWhiteSpace(filePath))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(filePath);

                        // Check if file is there  
                        if (syncFile.Exists)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(filePath);
                            imageContent = Convert.ToBase64String(filebyteArr);
                        }
                        else
                        {
                            imageContent = "";
                        }
                    }
                    else
                    {
                        imageContent = "";
                    }

                }
                if (!string.IsNullOrWhiteSpace(filePathForMasterSync))
                {
                    if (filePathForMasterSync.Contains(_sharedfolderpath))
                    {
                        filePathForMasterSync = filePathForMasterSync.Replace(_sharedfolderpath, "");
                    }
                }
                TB_M_PROCESS_MASTER_SYNC tmpProcessItem = new TB_M_PROCESS_MASTER_SYNC();

                if (!string.IsNullOrWhiteSpace(strCommandTextForLog))
                {
                    if (strCommandTextForLog.Contains(_sharedfolderpath))
                    {
                        strCommandTextForLog = strCommandTextForLog.Replace(_sharedfolderpath, "");
                    }
                }
                tmpProcessItem.QUERY_STRING = strCommandTextForLog;
                tmpProcessItem.TABLE_NAME = strTableName;
                tmpProcessItem.IMAGE_CONTENT = imageContent;
                tmpProcessItem.FILE_PATH = filePathForMasterSync;
                tmpProcessItem.ID = Convert.ToDecimal(Newvalue);
                tmpProcessItem.PLANT_CD = userPlantCode;
                tmpProcessItem.GROUP_ID = "";
                tmpProcessItem.PK_ID_DIVISION = userDivisionId;
                tmpProcessItem.SCHEDULE_PK_ID = START_SCHEDULE_PK_ID == 0 ? null : START_SCHEDULE_PK_ID;
                tmpProcessItem.MODIFIED_FLAG = modification;
                Save(ref sError, ref tmpProcessItem);
            }

            if (DictSyncColumnsVLT.Count > 0 && InsertFlag >= 0)
            {
                string sError = string.Empty;
                String filePath = String.Empty;
                String imageContent = String.Empty;
                var Newproperty = dataRow.GetType().GetProperty("PK_ID");
                var Newvalue = Newproperty.GetValue(dataRow);
                userPlantCode = GetUserPlantDetails(strTableName, Convert.ToDecimal(Newvalue));
                userDivisionId = GetUserDivisionDetails(strTableName, Convert.ToDecimal(Newvalue));

                if (DictSyncColumnsVLT.ContainsValue(1))
                {
                    filePath = AppDomain.CurrentDomain.BaseDirectory;
                    filePath = filePath.Substring(0, filePath.LastIndexOf(@"\"));
                    filePath = filePathForMasterSync;
                    if (!string.IsNullOrWhiteSpace(filePath))
                    {
                        System.IO.FileInfo syncFile = new System.IO.FileInfo(filePath);

                        // Check if file is there  
                        if (syncFile.Exists)
                        {
                            byte[] filebyteArr = System.IO.File.ReadAllBytes(filePath);
                            imageContent = Convert.ToBase64String(filebyteArr);
                        }
                        else
                        {
                            imageContent = "";
                        }
                    }
                    else
                    {
                        imageContent = "";
                    }
                }
                if (!string.IsNullOrWhiteSpace(filePathForMasterSync))
                {
                    if (filePathForMasterSync.Contains(_sharedfolderpath))
                    {
                        filePathForMasterSync = filePathForMasterSync.Replace(_sharedfolderpath, "");
                    }
                }
                TB_M_PROCESS_MASTER_SYNC_VLT tmpProcessItem = new TB_M_PROCESS_MASTER_SYNC_VLT();
                if (!string.IsNullOrWhiteSpace(strCommandTextForLogVLT))
                {
                    if (strCommandTextForLogVLT.Contains(_sharedfolderpath))
                    {
                        strCommandTextForLogVLT = strCommandTextForLogVLT.Replace(_sharedfolderpath, "");
                    }
                }
                tmpProcessItem.QUERY_STRING = strCommandTextForLogVLT;
                tmpProcessItem.TABLE_NAME = strTableName;
                tmpProcessItem.IMAGE_CONTENT = imageContent;
                tmpProcessItem.FILE_PATH = filePathForMasterSync;
                tmpProcessItem.ID = Convert.ToDecimal(Newvalue);
                tmpProcessItem.PLANT_CD = userPlantCode;
                tmpProcessItem.GROUP_ID = "";
                tmpProcessItem.PK_ID_DIVISION = userDivisionId;
                Save(ref sError, ref tmpProcessItem);
            }
            return rc;
        }

        private int Update<T>(ref String strErrorMessage, ref T dataRow, ref List<String> mlColumns)
        {
            Type mTableName = typeof(T);
            String strTableName = mTableName.Name;  //mTableName.GetType().Name;
            String strCommandText = "UPDATE " + strTableName + " SET ";

            MemberInfo[] arrMemberInfo;
            arrMemberInfo = dataRow.GetType().GetMembers();

            // Prepare Command Text names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        if (strColumnName != "PK_ID")
                        {
                            for (int i = 0; i < mlColumns.Count; i++)
                            {
                                if (mlColumns[i] == strColumnName)
                                {
                                    strCommandText = strCommandText + strColumnName + " = @" + strColumnName + ", ";
                                    break;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.Update() " + strCommandText);
                        log.Error("DBConnection.Update() " + strErrorMessage);

                        return -1;
                    }
                }
            }

            strCommandText = strCommandText.TrimEnd(' ');
            strCommandText = strCommandText.TrimEnd(',');
            strCommandText = strCommandText + " WHERE PK_ID = @PK_ID;";



            SqlCommand cmd = new SqlCommand(strCommandText);
            cmd.Connection = connection;
            cmd.CommandTimeout = 300; //60 Seconds.
            // AssignValues names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        mlColumns.Add("PK_ID");
                        for (int i = 0; i < mlColumns.Count; i++)
                        {
                            String strColumnName = propertyInfo.Name;
                            if (mlColumns[i] == strColumnName)
                            {
                                var property = dataRow.GetType().GetProperty(strColumnName);
                                var value = property.GetValue(dataRow);
                                cmd.Parameters.AddWithValue("@" + strColumnName, value);
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.Update() " + strCommandText);
                        log.Error("DBConnection.Update() " + strErrorMessage);

                        return -1;
                    }
                }
            }

            int rc;
            try
            {
                rc = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                log.Error("DBConnection.Update() " + strCommandText);
                log.Error("DBConnection.Update() " + strErrorMessage);

                return -1;
            }

            return rc;
        }


        //Code for public Funcitons......

        public String SearchAllColumns<T>(String strAndOr, ref T dataRow, String searchText)
        {
            String strQueryCondition = "WHERE";

            // get all public static properties of MyClass type
            MemberInfo[] arrMemberInfo;
            arrMemberInfo = dataRow.GetType().GetMembers();

            // write property names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    String strColumnName = propertyInfo.Name;
                    strQueryCondition = strQueryCondition + " " + strColumnName + " like '%" + searchText + "%' " + strAndOr + " ";
                }
            }

            TrimAndOr(strAndOr, ref strQueryCondition);
            return strQueryCondition;
        }

        public String SearchInColumns(String strAndOr, ref List<String> mlColumns, String searchText)
        {
            String strQueryCondition = "WHERE";

            for (int i = 0; i < mlColumns.Count; i++)
            {
                strQueryCondition = strQueryCondition + " " + mlColumns[i] + " like '%" + searchText + "%' " + strAndOr + " ";
            }

            TrimAndOr(strAndOr, ref strQueryCondition);

            return strQueryCondition;
        }

        public String PIHMS_Where(String strWhereCondition)
        {
            //String strWhereCondition_New;
            //strWhereCondition_New = strWhereCondition.Replace("WHERE ", "WHERE IsRowDeleted = 'N' and ");
            //return strWhereCondition_New;

            return strWhereCondition;
        }


        private int Select_ForSave<T>(ref String strErrorMessage, String strWhereCondition, ref T dataRow)
        {
            Type mTableName = typeof(T);

            String strTableName = mTableName.Name;  //mTableName.GetType().Name;


            strWhereCondition = PIHMS_Where(strWhereCondition);
            String strQuery = "SELECT TOP 1 * FROM " + strTableName + " WITH (NOLOCK) " + strWhereCondition;

            //Open connection
            if (this.OpenConnection(ref strErrorMessage) == true)
            {
                //Create Command
                SqlCommand cmd = new SqlCommand(strQuery, connection);
                //Create a data reader and Execute the command
                SqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    if (dataReader.HasRows)
                    {

                        // get all public static properties of MyClass type
                        MemberInfo[] arrMemberInfo;
                        arrMemberInfo = dataRow.GetType().GetMembers();

                        // write property names
                        foreach (MemberInfo propertyInfo in arrMemberInfo)
                        {
                            //Get Only Public Property;
                            if (propertyInfo.MemberType == MemberTypes.Property)
                            {
                                try
                                {
                                    String strColumnName = propertyInfo.Name;
                                    var property = dataRow.GetType().GetProperty(strColumnName);

                                    object value = dataReader[strColumnName];
                                    if (value == DBNull.Value)
                                        value = null;

                                    property.SetValue(dataRow, value, null);

                                }
                                catch (Exception ex)
                                {
                                    dataReader.Close();
                                    strErrorMessage = ex.Message;
                                    log.Error("DBConnection.Select_ForSave() " + strQuery);
                                    log.Error("DBConnection.Select_ForSave() " + strErrorMessage);
                                    return -1;
                                }
                            }
                        }

                        break;
                    }
                }

                //close Data Reader
                dataReader.Close();
                return 1;
            }
            else
            {
                return -2;
            }
        }

        public int Select<T>(ref String strErrorMessage, String strWhereCondition, ref T dataRow)
        {
            Type mTableName = typeof(T);

            String strTableName = mTableName.Name;  //mTableName.GetType().Name;


            strWhereCondition = PIHMS_Where(strWhereCondition);
            String strQuery = "SELECT * FROM " + strTableName + " WITH (NOLOCK) " + strWhereCondition;

            //Open connection
            if (this.OpenConnection(ref strErrorMessage) == true)
            {
                //Create Command
                SqlCommand cmd = new SqlCommand(strQuery, connection);
                //Create a data reader and Execute the command
                SqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    if (dataReader.HasRows)
                    {

                        // get all public static properties of MyClass type
                        MemberInfo[] arrMemberInfo;
                        arrMemberInfo = dataRow.GetType().GetMembers();

                        // write property names
                        foreach (MemberInfo propertyInfo in arrMemberInfo)
                        {
                            //Get Only Public Property;
                            if (propertyInfo.MemberType == MemberTypes.Property)
                            {
                                try
                                {
                                    String strColumnName = propertyInfo.Name;
                                    var property = dataRow.GetType().GetProperty(strColumnName);

                                    object value = dataReader[strColumnName];
                                    if (value == DBNull.Value)
                                        value = null;

                                    property.SetValue(dataRow, value, null);

                                }
                                catch (Exception ex)
                                {
                                    strErrorMessage = ex.Message;
                                    log.Error("DBConnection.Select() " + strQuery);
                                    log.Error("DBConnection.Select() " + strErrorMessage);
                                    return -1;
                                }
                            }
                        }

                        break;
                    }
                }

                //close Data Reader
                dataReader.Close();
                // CloseConnection(ref strErrorMessage);
                return 1;
            }
            else
            {
                return -2;
            }

            // CloseConnection(ref strErrorMessage);
        }

        public int Select<T>(ref String strErrorMessage, String strWhereCondition, ref List<T> mlRows)
        {
            Type mTableName = typeof(T);

            String strTableName = mTableName.Name;  //mTableName.GetType().Name;

            strWhereCondition = PIHMS_Where(strWhereCondition);
            String strQuery = "SELECT * FROM " + strTableName + " WITH (NOLOCK) " + strWhereCondition;

            //Open connection
            try
            {
                if (this.OpenConnection(ref strErrorMessage) == true)
                {
                    //Create Command
                    SqlCommand cmd = new SqlCommand(strQuery, connection);
                    //Create a data reader and Execute the command
                    SqlDataReader dataReader = cmd.ExecuteReader();

                    //Read the data and store them in the list
                    while (dataReader.Read())
                    {
                        if (dataReader.HasRows)
                        {
                            //Create New Instace of the Table Row Object
                            T T_Object = Activator.CreateInstance<T>();

                            // get all public static properties of MyClass type
                            MemberInfo[] arrMemberInfo;
                            arrMemberInfo = T_Object.GetType().GetMembers();

                            // write property names
                            foreach (MemberInfo propertyInfo in arrMemberInfo)
                            {
                                //Get Only Public Property;
                                if (propertyInfo.MemberType == MemberTypes.Property)
                                {
                                    try
                                    {
                                        String strColumnName = propertyInfo.Name;
                                        var property = T_Object.GetType().GetProperty(strColumnName);

                                        object value = dataReader[strColumnName];
                                        if (value == DBNull.Value)
                                            value = null;

                                        property.SetValue(T_Object, value, null);
                                    }
                                    catch (Exception ex)
                                    {
                                        strErrorMessage = ex.Message;
                                        log.Error("DBConnection.Select() " + strQuery);
                                        log.Error("DBConnection.Select() " + strErrorMessage);
                                        return -1;
                                    }
                                }
                            }

                            //Adding the Read Row to the List
                            mlRows.Add(T_Object);
                        }
                    }

                    //close Data Reader
                    dataReader.Close();
                    // CloseConnection(ref strErrorMessage);
                    return mlRows.Count();
                }
                else
                {
                    return -2;
                }

            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                log.Error("DBConnection.Select() " + strQuery);
                log.Error("DBConnection.Select() " + strErrorMessage);
                return -1;
            }

            // CloseConnection(ref strErrorMessage);
            return 0;
        }

        public int Select<T>(ref String strErrorMessage, ref List<String> mlColumns, String strWhereCondition, ref List<T> mlRows)
        {
            Type mTableName = typeof(T);

            String strTableName = mTableName.Name;  //mTableName.GetType().Name;

            strWhereCondition = PIHMS_Where(strWhereCondition);
            String strQuery = "SELECT";
            for (int i = 0; i < mlColumns.Count; i++)
            {
                strQuery = strQuery + " " + mlColumns[i] + ",";
            }
            strQuery = strQuery.TrimEnd(',');
            strQuery = strQuery + " FROM " + strTableName + " WITH (NOLOCK) " + strWhereCondition;

            //Open connection
            if (this.OpenConnection(ref strErrorMessage) == true)
            {
                //Create Command
                SqlCommand cmd = new SqlCommand(strQuery, connection);
                //Create a data reader and Execute the command
                SqlDataReader dataReader = cmd.ExecuteReader();

                //Read the data and store them in the list
                while (dataReader.Read())
                {
                    if (dataReader.HasRows)
                    {
                        //Create New Instace of the Table Row Object
                        T T_Object = Activator.CreateInstance<T>();

                        // get only Specified columns
                        for (int i = 0; i < mlColumns.Count; i++)
                        {
                            try
                            {
                                String strColumnName = mlColumns[i];
                                var property = T_Object.GetType().GetProperty(strColumnName);

                                object value = dataReader[strColumnName];
                                if (value == DBNull.Value)
                                    value = null;

                                property.SetValue(T_Object, value, null);
                            }
                            catch (Exception ex)
                            {
                                // CloseConnection(ref strErrorMessage);
                                strErrorMessage = ex.Message;
                                log.Error("DBConnection.Select() " + strQuery);
                                log.Error("DBConnection.Select() " + strErrorMessage);

                                return -1;
                            }
                        }

                        //Adding the Read Row to the List
                        mlRows.Add(T_Object);
                    }
                }

                //close Data Reader
                dataReader.Close();

                // CloseConnection(ref strErrorMessage);
                return mlRows.Count();
            }
            else
            {
                // CloseConnection(ref strErrorMessage);
                return -2;
            }

            // CloseConnection(ref strErrorMessage);
            return 0;
        }

        public int SelectScalar(ref String strErrorMessage, String strQuery, ref object res)
        {
            if (this.OpenConnection(ref strErrorMessage) == true)
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(strQuery, connection);
                    res = cmd.ExecuteScalar();
                    // CloseConnection(ref strErrorMessage);
                    return 1;
                }
                catch (Exception ex)
                {
                    strErrorMessage = ex.Message;
                    log.Error("DBConnection.SelectScalar() " + strQuery);
                    log.Error("DBConnection.SelectScalar() " + strErrorMessage);
                    return -1;
                }
            }
            else
            {
                return -2;
            }

            // CloseConnection(ref strErrorMessage);
            return 0;
        }

        public int Save<T>(ref String strErrorMessage, ref T m_Row)
        {
            //Open connection


            if (this.OpenConnection(ref strErrorMessage) == false)
            {
                return -1;
            }

            T t1 = m_Row;
            var property = t1.GetType().GetProperty("PK_ID");
            decimal value = (decimal)property.GetValue(t1);
            if (value == 0)
            {
                if (Insert(ref strErrorMessage, ref t1) < 0)
                {
                    // this.CloseConnection(ref strErrorMessage);
                    return -1;
                }
            }
            else
            {
                if (Update(ref strErrorMessage, ref t1) < 0)
                {
                    // this.CloseConnection(ref strErrorMessage);
                    return -1;
                }
            }

            //Just Give 100 Milisecond sleep.
            Thread.Sleep(100);

            // this.CloseConnection(ref strErrorMessage);
            return 0;
        }

        public int Save<T>(ref String strErrorMessage, ref List<T> mlRows)
        {
            //Open connection


            if (this.OpenConnection(ref strErrorMessage) == false)
            {
                return -1;
            }

            for (int i = 0; i < mlRows.Count; i++)
            {
                T t1 = mlRows[i];
                var property = t1.GetType().GetProperty("PK_ID");
                decimal value = (decimal)property.GetValue(t1);
                if (value == 0)
                {
                    if (Insert(ref strErrorMessage, ref t1) < 0)
                    {
                        // this.CloseConnection(ref strErrorMessage);
                        return -1;
                    }
                }
                else
                {
                    if (Update(ref strErrorMessage, ref t1) < 0)
                    {
                        // this.CloseConnection(ref strErrorMessage);
                        return -1;
                    }
                }

                //Just Give 100 Milisecond sleep.
                Thread.Sleep(100);
            }

            // this.CloseConnection(ref strErrorMessage);
            return 0;
        }

        public int InsertWithPK<T>(ref String strErrorMessage, ref List<T> mlRows)
        {
            //Open connection


            if (this.OpenConnection(ref strErrorMessage) == false)
            {
                return -1;
            }

            for (int i = 0; i < mlRows.Count; i++)
            {
                T t1 = mlRows[i];
                if (Insert(ref strErrorMessage, ref t1) < 0)
                {
                    // this.CloseConnection(ref strErrorMessage);
                    return -1;
                }

                //Just Give 100 Milisecond sleep.
                Thread.Sleep(100);
            }

            // this.CloseConnection(ref strErrorMessage);
            return 0;
        }




        public int Save<T>(ref String strErrorMessage, ref List<T> mlRows, ref List<String> mlColumns)
        {
            //Open connection
            if (this.OpenConnection(ref strErrorMessage) == false)
            {
                return -1;
            }

            for (int i = 0; i < mlRows.Count; i++)
            {
                T t1 = mlRows[i];
                var property = t1.GetType().GetProperty("ID");
                long value = (long)property.GetValue(t1);
                if (value == 0)
                {
                    if (Insert(ref strErrorMessage, ref t1) < 0)
                    {
                        // this.CloseConnection(ref strErrorMessage);
                        return -1;
                    }
                }
                else
                {
                    if (Update(ref strErrorMessage, ref t1, ref mlColumns) < 0)
                    {
                        // this.CloseConnection(ref strErrorMessage);
                        return -1;
                    }
                }
            }

            // this.CloseConnection(ref strErrorMessage);
            return 0;
        }

        public int DeleteAllRows<T>(ref String strErrorMessage, ref T dr)
        {
            //Open connection
            if (this.OpenConnection(ref strErrorMessage) == false)
            {
                return -1;
            }

            Type mTableName = typeof(T);
            String strCommandText = "DELETE  FROM " + mTableName.Name;
            SqlCommand cmd = new SqlCommand(strCommandText);
            cmd.Connection = connection;
            cmd.CommandTimeout = 300; //60 Seconds.

            int rc;
            try
            {
                rc = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                log.Error("DBConnection.DeleteAllRows() " + strCommandText);
                log.Error("DBConnection.DeleteAllRows() " + strErrorMessage);
                return -1;
            }

            // this.CloseConnection(ref strErrorMessage);
            return 0;
        }

        public int DeleteAllRows(ref String strErrorMessage, String strTable)
        {
            //Open connection
            if (this.OpenConnection(ref strErrorMessage) == false)
            {
                return -1;
            }

            String strCommandText = "DELETE  FROM " + strTable;
            SqlCommand cmd = new SqlCommand(strCommandText);
            cmd.Connection = connection;
            cmd.CommandTimeout = 300; //60 Seconds.

            int rc;
            try
            {
                rc = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                log.Error("DBConnection.DeleteAllRows() " + strCommandText);
                log.Error("DBConnection.DeleteAllRows() " + strErrorMessage);

                return -1;
            }

            // this.CloseConnection(ref strErrorMessage);
            return 0;
        }

        public int DeleteAllRowsCondition(ref String strErrorMessage, String strTable, String condition,decimal? pkIdDivision=null)
        {
            //Open connection
            if (this.OpenConnection(ref strErrorMessage) == false)
            {
                return -1;
            }
            //int? userDivisionId = null;
            String strCommandText = "DELETE  FROM " + strTable + " " + condition;
            SqlCommand cmd = new SqlCommand(strCommandText);
            cmd.Connection = connection;
            cmd.CommandTimeout = 300; //60 Seconds.

            int rc;
            try
            {
                rc = cmd.ExecuteNonQuery();

                Dictionary<String, int> DictSyncColumns = new Dictionary<string, int>();
                DictSyncColumns = GetMasterTableDetails(strTable);
                //userDivisionId = GetUserDivisionDetails(strTable, Convert.ToDecimal(Newvalue));

                if (DictSyncColumns.Count > 0)
                {
                    TB_M_PROCESS_MASTER_SYNC tmpProcessItem = new TB_M_PROCESS_MASTER_SYNC();
                    if (!string.IsNullOrWhiteSpace(strCommandText))
                    {
                        if (strCommandText.Contains(_sharedfolderpath))
                        {
                            strCommandText = strCommandText.Replace(_sharedfolderpath, "");
                        }
                    }
                    tmpProcessItem.QUERY_STRING = strCommandText;
                    tmpProcessItem.TABLE_NAME = strTable;
                    tmpProcessItem.IMAGE_CONTENT = "";
                    tmpProcessItem.FILE_PATH = "";
                    tmpProcessItem.ID = 0;
                    tmpProcessItem.PLANT_CD = "";
                    tmpProcessItem.GROUP_ID = "";
                    tmpProcessItem.PK_ID_DIVISION = (pkIdDivision.HasValue && pkIdDivision > 0) ? (decimal?)pkIdDivision : null;
                    Save(ref strErrorMessage, ref tmpProcessItem);
                }
            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                log.Error("DBConnection.DeleteAllRowsCondition() " + strCommandText);
                log.Error("DBConnection.DeleteAllRowsCondition() " + strErrorMessage);

                return -1;
            }
            // this.CloseConnection(ref strErrorMessage);
            return 0;
        }

        public int AssignCreaterData<T>(long strStaffID, ref String strErrorMessage, ref T dataRow)
        {
            DateTime dt = DateTime.Now;
            PropertyInfo[] arrPropertyInfo = dataRow.GetType().GetProperties();

            // Prepare Command Text names
            foreach (PropertyInfo propertyInfo in arrPropertyInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        switch (strColumnName)
                        {
                            case "CreatedStaffID":
                                propertyInfo.SetValue(dataRow, strStaffID);
                                break;
                            case "CreatedDateTime":
                                propertyInfo.SetValue(dataRow, dt);
                                break;
                            case "UpdatedStaffID":
                                propertyInfo.SetValue(dataRow, strStaffID);
                                break;
                            case "UpdatedDateTime":
                                propertyInfo.SetValue(dataRow, dt);
                                break;
                            case "IsRowDeleted":
                                propertyInfo.SetValue(dataRow, "N");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        return -1;
                    }
                }
            }

            return 0;
        }

        public int AssignCreaterData<T>(long strStaffID, ref String strErrorMessage, ref List<T> mlRows)
        {
            for (int i = 0; i < mlRows.Count; i++)
            {
                T t1 = mlRows[i];
                AssignCreaterData(strStaffID, ref strErrorMessage, ref t1);
            }
            return 0;
        }

        public int AssignUpdaterData<T>(long strStaffID, ref String strErrorMessage, ref T dataRow)
        {
            DateTime dt = DateTime.Now;
            PropertyInfo[] arrPropertyInfo = dataRow.GetType().GetProperties();

            // Prepare Command Text names
            foreach (PropertyInfo propertyInfo in arrPropertyInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        switch (strColumnName)
                        {
                            case "UpdatedStaffID":
                                propertyInfo.SetValue(dataRow, strStaffID);
                                break;
                            case "UpdatedDateTime":
                                propertyInfo.SetValue(dataRow, dt);
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.AssignUpdaterData() " + strErrorMessage);
                        return -1;
                    }
                }
            }

            return 0;
        }

        public int AssignUpdaterData<T>(long strStaffID, ref String strErrorMessage, ref List<T> mlRows)
        {
            for (int i = 0; i < mlRows.Count; i++)
            {
                T t1 = mlRows[i];
                AssignUpdaterData(strStaffID, ref strErrorMessage, ref t1);
            }
            return 0;
        }

        public String getWhereContionIDList<T>(ref List<T> mlRows)
        {
            String strCondition = " WHERE ";

            for (int i = 0; i < mlRows.Count; i++)
            {
                try
                {
                    T t1 = mlRows[i];
                    var property = t1.GetType().GetProperty("ID");
                    long value = (long)property.GetValue(t1);

                    if (i == 0)
                    {
                        strCondition = strCondition + " ID = " + value.ToString();
                    }
                    else
                    {
                        strCondition = strCondition + " or ID = " + value.ToString();
                    }
                }
                catch (Exception ex)
                {
                    strErrorMessage = ex.Message;
                    continue;
                }
            }

            return strCondition;
        }


        private int GetInsertCommand<T>(ref String strErrorMessage, ref T dataRow, ref String strCommandText)
        {
            Type mTableName = typeof(T);
            String strTableName = mTableName.Name;  //mTableName.GetType().Name;
            strCommandText = "INSERT INTO " + strTableName + " (";

            MemberInfo[] arrMemberInfo;
            arrMemberInfo = mTableName.GetMembers();

            // Prepare Command Text names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        strCommandText = strCommandText + strColumnName + ", ";
                        var property = dataRow.GetType().GetProperty(strColumnName);
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.GetInsertCommand() " + strCommandText);
                        log.Error("DBConnection.GetInsertCommand() " + strErrorMessage);

                        return -1;
                    }
                }
            }

            strCommandText = strCommandText.TrimEnd(' ');
            strCommandText = strCommandText.TrimEnd(',');
            strCommandText = strCommandText + ") VALUES ";


            String strSingleRowValue = " ( ";

            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        var property = dataRow.GetType().GetProperty(strColumnName);
                        var value = property.GetValue(dataRow);
                        var valuetype = value.GetType();
                        strSingleRowValue = strSingleRowValue + value;
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.GetInsertCommand() " + strCommandText);
                        log.Error("DBConnection.GetInsertCommand() " + strErrorMessage);

                        return -1;
                    }
                }
            }

            return 0;
        }



        public int InsertSingleQuery<T>(ref String strErrorMessage, ref List<T> mlRows)
        {
            if (mlRows.Count <= 0)
            {
                strErrorMessage = "There is no rows list to Insert mlRows.Count = " + mlRows.Count.ToString();
                return -1;
            }


            T t1 = mlRows[0];
            Type mTableName = typeof(T);
            String strTableName = mTableName.Name;  //mTableName.GetType().Name;
            String strCommandText = "INSERT INTO " + strTableName + " (";

            MemberInfo[] arrMemberInfo;
            arrMemberInfo = mTableName.GetMembers();

            // Prepare Command Text names
            foreach (MemberInfo propertyInfo in arrMemberInfo)
            {
                //Get Only Public Property;
                if (propertyInfo.MemberType == MemberTypes.Property)
                {
                    try
                    {
                        String strColumnName = propertyInfo.Name;
                        strCommandText = strCommandText + strColumnName + ", ";
                        var property = t1.GetType().GetProperty(strColumnName);
                    }
                    catch (Exception ex)
                    {
                        strErrorMessage = ex.Message;
                        return -1;
                    }
                }
            }

            strCommandText = strCommandText.TrimEnd(' ');
            strCommandText = strCommandText.TrimEnd(',');
            strCommandText = strCommandText + ") VALUES ";

            for (int i = 0; i < mlRows.Count; i++)
            {
                String strSingleRowValue = " ( ";

                T dataRow = mlRows[i];

                foreach (MemberInfo propertyInfo in arrMemberInfo)
                {
                    //Get Only Public Property;
                    if (propertyInfo.MemberType == MemberTypes.Property)
                    {
                        try
                        {
                            String strColumnName = propertyInfo.Name;
                            var property = dataRow.GetType().GetProperty(strColumnName);
                            var value = property.GetValue(dataRow);


                            String ValueString = "";
                            if (value != null)
                            {
                                ValueString = value.ToString();
                                var valuetype = value.GetType();
                                switch (valuetype.Name)
                                {
                                    case "Int64":
                                    case "Int32":
                                    case "Decimal":
                                        strSingleRowValue = strSingleRowValue + ValueString + ", ";
                                        break;
                                    case "DateTime":
                                        DateTime dtVal = (DateTime)value;
                                        ValueString = dtVal.ToString("yyyy-MM-dd HH:mm:ss");
                                        strSingleRowValue = strSingleRowValue + " '" + ValueString + "' , ";
                                        break;
                                    case "String":
                                        strSingleRowValue = strSingleRowValue + " '" + ValueString + "' , ";
                                        break;
                                    default:
                                        strSingleRowValue = strSingleRowValue + " '" + ValueString + "' , ";
                                        break;
                                }
                            }
                            else
                            {
                                strSingleRowValue = strSingleRowValue + " NULL, ";
                            }



                        }
                        catch (Exception ex)
                        {
                            strErrorMessage = ex.Message;
                            log.Error("DBConnection.InsertSingleQuery() " + strCommandText);
                            log.Error("DBConnection.InsertSingleQuery() " + strErrorMessage);
                            return -1;
                        }
                    }
                }

                strSingleRowValue = strSingleRowValue.TrimEnd(' ');
                strSingleRowValue = strSingleRowValue.TrimEnd(',');
                strSingleRowValue = strSingleRowValue + "), ";

                strCommandText = strCommandText + strSingleRowValue;
            }

            strCommandText = strCommandText.TrimEnd(' ');
            strCommandText = strCommandText.TrimEnd(',');


            if (this.OpenConnection(ref strErrorMessage) == false)
            {
                return -2;
            }

            SqlCommand cmd = new SqlCommand(strCommandText);
            cmd.Connection = connection;

            int rc;
            try
            {
                rc = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                log.Error("DBConnection.InsertSingleQuery() " + strCommandText);
                log.Error("DBConnection.InsertSingleQuery() " + strErrorMessage);

                return -1;
            }

            // this.CloseConnection(ref strErrorMessage);
            return 0;
        }


        public int ExecureNonQuery(ref String strErrorMessage, String strCommandText)
        {
            if (this.OpenConnection(ref strErrorMessage) == false)
            {
                return -1;
            }

            SqlCommand cmd = new SqlCommand(strCommandText);
            cmd.Connection = connection;
            cmd.CommandTimeout = 300; //60 Seconds.

            int rc;
            try
            {
                rc = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                log.Error("DBConnection.ExecureNonQuery() " + strCommandText);
                log.Error("DBConnection.ExecureNonQuery() " + strErrorMessage);

                return -1;
            }

            return 0;
        }

        public int SelectQuery(ref String strErrorMessage, String strWhereCondition, ref DataTable mlTable)
        {
            String strQuery = strWhereCondition;

            //Open connection
            try
            {
                if (this.OpenConnection(ref strErrorMessage) == true)
                {
                    SqlDataReader dataReader;
                    //Create Command
                    SqlCommand cmd = new SqlCommand(strQuery, connection);
                    //Create a data reader and Execute the command
                    dataReader = cmd.ExecuteReader();

                    //Read the data and store them in the list

                    mlTable.Load(dataReader);

                    //close Data Reader
                    dataReader.Close();
                    // CloseConnection(ref strErrorMessage);
                    return mlTable.Rows.Count;
                }
                else
                {
                    return -2;
                }

            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                log.Error("DBConnection.Select() " + strQuery);
                log.Error("DBConnection.Select() " + strErrorMessage);
                return -1;
            }

            return 0;
        }

        public int ExecuteSql(ref string strErrorMessage, string strQuery, ref DataTable mlTable)
        {
            SqlCommand cmd = null;
            int iReturnValue = 0;
            int retryCount = 0;
            int maxRetries = 3;
            bool success = false;
            while (retryCount < maxRetries && !success)
            {
                try
                {
                    if (this.OpenConnection(ref strErrorMessage))
                    {
                        cmd = new SqlCommand(strQuery, connection);
                        cmd.Transaction = cmd.Connection.BeginTransaction();
                        cmd.CommandTimeout = 900;
                        using (SqlDataReader dataReader = cmd.ExecuteReader())
                        {
                            mlTable.Clear();
                            mlTable.Load(dataReader);
                            dataReader.Close();
                        }
                        iReturnValue = mlTable.Rows.Count;
                        cmd.Transaction.Commit();
                        success = true;
                    }
                    else
                    {
                        iReturnValue = -2;
                        success = true;
                    }
                }
                catch (SqlException ex) when (ex.Number == 1205)
                {
                    retryCount++;
                    if (cmd?.Transaction != null)
                        cmd.Transaction.Rollback();
                    if (retryCount < maxRetries)
                    {
                        System.Threading.Thread.Sleep(1000);
                    }
                    else
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.Select() " + strQuery);
                        log.Error("DBConnection.Select() " + strErrorMessage);
                        iReturnValue = -2;
                    }
                }
                catch (Exception ex)
                {
                    if (cmd?.Transaction != null)
                        cmd.Transaction.Rollback();
                    strErrorMessage = ex.Message;
                    log.Error("DBConnection.Select() " + strQuery);
                    log.Error("DBConnection.Select() " + strErrorMessage);
                    iReturnValue = -2;
                    success = true;
                }
                finally
                {
                    cmd = null;
                }
            }
            return iReturnValue;
        }
        public int ExecuteSql(ref string strErrorMessage, string strQuery)
        {
            SqlCommand cmd = null;
            int iReturnValue = 0;
            int retryCount = 0;
            int maxRetries = 3;
            bool success = false;

            while (retryCount < maxRetries && !success)
            {
                try
                {
                    if (this.OpenConnection(ref strErrorMessage))
                    {
                        cmd = new SqlCommand(strQuery, connection);
                        cmd.Transaction = cmd.Connection.BeginTransaction();
                        cmd.CommandTimeout = 900;

                        iReturnValue = cmd.ExecuteNonQuery();

                        cmd.Transaction.Commit();
                        success = true;
                    }
                    else
                    {
                        iReturnValue = -2;
                        success = true;
                    }
                }
                catch (SqlException ex) when (ex.Number == 1205) // Deadlock
                {
                    retryCount++;

                    if (cmd?.Transaction != null)
                        cmd.Transaction.Rollback();

                    if (retryCount < maxRetries)
                    {
                        System.Threading.Thread.Sleep(1000);
                    }
                    else
                    {
                        strErrorMessage = ex.Message;
                        log.Error("DBConnection.ExecuteSql() " + strQuery);
                        log.Error("DBConnection.ExecuteSql() " + strErrorMessage);
                        iReturnValue = -2;
                        success = true;
                    }
                }
                catch (Exception ex)
                {
                    if (cmd?.Transaction != null)
                        cmd.Transaction.Rollback();

                    strErrorMessage = ex.Message;
                    log.Error("DBConnection.ExecuteSql() " + strQuery);
                    log.Error("DBConnection.ExecuteSql() " + strErrorMessage);
                    iReturnValue = -2;
                    success = true;
                }
                finally
                {
                    cmd = null;
                }
            }
            return iReturnValue;
        }
        public int ExecuteSql(ref String strErrorMessage, List<String> strQueries, ref DataSet oDsResults)
        {
            SqlCommand cmd = new SqlCommand();
            int iReturnValue = 0;
            int maxRetries = 3;
            int attempt = 0;
            string sql = string.Empty;

            while (attempt < maxRetries)
            {
                attempt++;
                try
                {
                    //Open connection
                    if (this.OpenConnection(ref strErrorMessage) == true)
                    {
                        SqlDataReader dataReader;
                        //Create Command
                        cmd = new SqlCommand("", connection);
                        cmd.Transaction = cmd.Connection.BeginTransaction();
                        cmd.CommandTimeout = 900;
                        foreach (String oSql in strQueries)
                        {
                            sql = oSql;
                            DataTable oDtResults = new DataTable();

                            cmd.CommandText = oSql;
                            //Create a data reader and Execute the command
                            dataReader = cmd.ExecuteReader();

                            //Read the data and store them in the list
                            oDtResults.Load(dataReader);
                            oDsResults.Tables.Add(oDtResults);
                            //close Data Reader
                            dataReader.Close();
                        }
                        iReturnValue = oDsResults.Tables.Count;
                    }
                    else
                    {
                        iReturnValue = -2;
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 1205)
                    {
                        strErrorMessage = $"Deadlock occurred. Retrying {attempt} of {maxRetries}...";
                        log.Warn(strErrorMessage);

                        if (cmd.Transaction != null)
                            cmd.Transaction.Rollback();

                        if (attempt < maxRetries)
                            System.Threading.Thread.Sleep(1000);
                        else
                            iReturnValue = -2;
                        log.Error("ExecuteSql" + sql);
                        log.Error("ExecuteSql" + strErrorMessage);
                        continue;
                    }
                    else
                    {
                        strErrorMessage = ex.Message;
                        log.Error("ExecuteSql");
                        log.Error("ExecuteSql" + strErrorMessage);
                        iReturnValue = -2;
                        break;
                    }
                }
                catch (Exception ex)
                {
                    strErrorMessage = ex.Message;
                    log.Error("ExecuteSql");
                    log.Error("ExecuteSql" + strErrorMessage);
                    iReturnValue = -2;
                    break;
                }
                finally
                {
                    if (iReturnValue >= 0)
                    {
                        if (cmd.Transaction != null)
                            cmd.Transaction.Commit();
                        cmd.Transaction = null;
                    }
                    else
                    {
                        if (cmd.Transaction != null)
                            cmd.Transaction.Rollback();
                        cmd.Transaction = null;
                    }
                }
                break; // success - exit retry loop
            }
            return iReturnValue;
        }
        public int ExecuteSql(ref String strErrorMessage, List<String> strQueries)
        {
            SqlCommand cmd = new SqlCommand();
            int iReturnValue = 0;
            //Open connection
            try
            {
                if (this.OpenConnection(ref strErrorMessage) == true)
                {
                    //Create Command
                    cmd = new SqlCommand("", connection);
                    cmd.Transaction = cmd.Connection.BeginTransaction();
                    cmd.CommandTimeout = 900;
                    foreach (String oSql in strQueries)
                    {
                        cmd.CommandText = oSql;
                        iReturnValue = cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    iReturnValue = -2;
                }
            }
            catch (Exception ex)
            {
                strErrorMessage = ex.Message;
                iReturnValue = -2;
            }
            finally
            {
                if (iReturnValue >= 0)
                {
                    if (cmd.Transaction != null)
                        cmd.Transaction.Commit();
                    cmd.Transaction = null;
                }
                else
                {
                    if (cmd.Transaction != null)
                        cmd.Transaction.Rollback();
                    cmd.Transaction = null;
                }
            }
            return iReturnValue;
        }
        public string GetGeneratedSQL(SqlCommand cmd)
        {
            string query = cmd.CommandText;

            foreach (SqlParameter prm in cmd.Parameters)
            {
                switch (prm.SqlDbType)
                {
                    case SqlDbType.Bit:
                        int boolToInt = (bool)prm.Value ? 1 : 0;
                        query = query.Replace(prm.ParameterName, string.Format("{0}", (bool)prm.Value ? 1 : 0));
                        break;
                    case SqlDbType.Decimal:
                    case SqlDbType.BigInt:
                    case SqlDbType.SmallInt:
                    case SqlDbType.TinyInt:
                    case SqlDbType.Float:
                    case SqlDbType.Int:
                        //query = query.Replace(prm.ParameterName, string.Format("{0}", prm.Value));
                        int place = query.LastIndexOf(prm.ParameterName);
                        query = query.Remove(place, prm.ParameterName.Length).Insert(place, prm.Value.ToString());
                        break;
                    case SqlDbType.VarChar:
                    case SqlDbType.Char:
                    case SqlDbType.NText:
                    case SqlDbType.NVarChar:
                    case SqlDbType.Text:
                    case SqlDbType.Time:
                    case SqlDbType.Xml:
                        string replaceSingleQuotes = prm.Value.ToString().Replace("'", "''");
                        query = query.Replace(prm.ParameterName, string.Format("'{0}'", replaceSingleQuotes));
                        break;
                    case SqlDbType.DateTime:
                    case SqlDbType.DateTime2:
                    case SqlDbType.DateTimeOffset:
                        DateTime myDateTime = DateTime.Now;
                        DateTime.TryParse(prm.Value.ToString(), out myDateTime);
                        string sqlFormattedDate = myDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff");
                        query = query.Replace(prm.ParameterName, string.Format("'{0}'", sqlFormattedDate));
                        break;
                    default:
                        query = query.Replace(prm.ParameterName, string.Format("'{0}'", prm.Value));
                        break;
                }
            }

            return query;
        }
        private string GetUserPlantDetails(string TableName, decimal pkId)
        {
            string SqlQuery = string.Empty;
            string errorMessage = string.Empty;
            string plantCode = string.Empty;
            DataTable tmpPlantDetails = new DataTable();
            switch (TableName)
            {
                case "TB_M_DIVISION_MASTER":
                case "TB_M_LINE_MASTER":
                case "TB_M_SUFFIX_MASTER":
                case "TB_M_PROCESS_MASTER":
                case "TB_M_MODEL_COLOR":
                case "TB_M_GROUP_MASTER":
                case "TB_M_SUB_ASSEMBLY_PART_MASTER":
                case "TB_M_PROCESS_GROUP_MAP":
                    SqlQuery = "SELECT PM.PLANT_CD FROM " + TableName + " TBM JOIN TB_M_PLANT_MASTER PM ON TBM.PK_ID_PLANT = PM.PK_ID WHERE TBM.PK_ID = " + pkId;
                    break;
                case "TB_M_SPEC_CHECKLIST_MASTER":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_SPEC_CHECKLIST_MASTER SCM 
                                    JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE SCM.PK_ID = " + pkId;
                    break;
                case "TB_M_SPEC_CONDITION":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_SPEC_CONDITION SC 
                                    JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON SC.PK_ID_SPEC_CHECKITEM = SCM.PK_ID
                                    JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE SC.PK_ID = " + pkId;
                    break;
                case "TB_M_SPEC_CHECKLIST_MAPPING":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_SPEC_CHECKLIST_MAPPING SC 
                                    JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON SC.PK_ID_SPEC_CHECK_ITEM = SCM.PK_ID
                                    JOIN TB_M_MODEL_MASTER MM ON SCM.PK_ID_MODEL_CODE = MM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE SC.PK_ID = " + pkId;
                    break;
                case "TB_M_INSP_CHECKITEM":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_INSP_CHECKITEM IC
                                    JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE IC.PK_ID = " + pkId;
                    break;
                case "TB_M_INSP_CHECKITEM_PHOTOGRID":
                    SqlQuery = @"select PM.PLANT_CD from TB_M_INSP_CHECKITEM_PHOTOGRID ET
                                    JOIN TB_M_PLANT_MASTER PM ON ET.PK_ID_PLANT = PM.PK_ID WHERE ET.PK_ID = " + pkId;
                    break;
                case "TB_M_INSP_CHKITEM_GRP_MAPPING":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_INSP_CHKITEM_GRP_MAPPING ICM 
                                    JOIN TB_M_INSP_CHECKITEM IC ON ICM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                                    JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE ICM.PK_ID = " + pkId;
                    break;
                case "TB_M_CHKITEM_GR_ABNORML_CON_MAP":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_CHKITEM_GR_ABNORML_CON_MAP CACM 
                                    JOIN TB_M_INSP_CHECKITEM IC ON CACM.PK_ID_INSP_CHEKITEM = IC.PK_ID
                                    JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE CACM.PK_ID = " + pkId;
                    break;
                case "TB_M_CHECK_ITEM_SFX_PR_MAP":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_CHECK_ITEM_SFX_PR_MAP CISPM 
                                    JOIN TB_M_INSP_CHECKITEM IC ON CISPM.PK_ID_INSP_CHECK_ITEM = IC.PK_ID
                                    JOIN TB_M_MODEL_MASTER MM ON IC.PK_ID_MODEL_CODE = MM.PK_ID
                                    JOIN TB_M_PLANT_MASTER PM ON MM.PK_ID_PLANT = PM.PK_ID WHERE CISPM.PK_ID = " + pkId;
                    break;
                case "TB_M_ENGINE_TYPE":
                    //SqlQuery = @"select PM.PLANT_CD from TB_M_ENGINE_TYPE ET
                    //                left join TB_M_KATASHIKI_MASTER KM on KM.PK_ID_ENGINE_TYPE = ET.PK_ID
                    //                left join TB_M_PLANT_MASTER PM on PM.PK_ID = KM.PK_ID_PLANT WHERE ET.PK_ID = " + pkId;
                    SqlQuery = @"select PM.PLANT_CD from TB_M_ENGINE_TYPE ET
                                left join TB_M_PLANT_MASTER PM on PM.PK_ID = ET.PK_ID_PLANT  where ET.PK_ID = " + pkId;
                    break;
                case "TB_M_GRADE_TYPE":
                    //SqlQuery = @"select PM.PLANT_CD from TB_M_GRADE_TYPE GT
                    //                left join TB_M_KATASHIKI_MASTER KM on KM.PK_ID_GRADE_TYPE = GT.PK_ID
                    //                left join TB_M_PLANT_MASTER PM on PM.PK_ID = KM.PK_ID_GRADE_TYPE where GT.PK_ID = " + pkId;

                    SqlQuery = @"select PM.PLANT_CD from TB_M_GRADE_TYPE GT
                                left join TB_M_PLANT_MASTER PM on PM.PK_ID = GT.PK_ID_PLANT  where GT.PK_ID = " + pkId;
                    break;
                case "TB_M_KATASHIKI_MASTER":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_KATASHIKI_MASTER KM
                                    left join TB_M_PLANT_MASTER PM on PM.PK_ID = KM.PK_ID_PLANT WHERE  KM.PK_ID = " + pkId;
                    break;
                case "TB_M_MANUAL_SFX_MAP":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_MANUAL_SFX_MAP MSM
                                    left join TB_M_PLANT_MASTER PM on PM.PK_ID = MSM.PK_ID_PLANT WHERE  MSM.PK_ID = " + pkId;
                    break;
                case "TB_M_SPECITEM_FAMILY":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_SPECITEM_FAMILY SF
                              LEFT JOIN TB_M_PLANT_MASTER PM ON PM.PK_ID = SF.PK_ID_PLANT
                              where SF.PK_ID = " + pkId;
                    break;
                case "TB_M_RABBITCHASE_FAMILY":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_RABBITCHASE_FAMILY RF
                              LEFT JOIN TB_M_PLANT_MASTER PM ON PM.PK_ID = RF.PK_ID_PLANT
                              where RF.PK_ID = " + pkId;
                    break;
                case "TB_M_DEFINED_HENKATHEN":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_DEFINED_HENKATHEN DH
                              LEFT JOIN TB_M_PLANT_MASTER PM ON PM.PK_ID = DH.PK_ID_PLANT
                             WHERE DH.PK_ID= " + pkId;
                    break;
                case "TB_M_SCHEDULE":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_SCHEDULE SC
                              LEFT JOIN TB_M_PLANT_MASTER PM ON PM.PK_ID = SC.PK_ID_PLANT
                             WHERE SC.PK_ID= " + pkId;
                    break;
                case "TB_M_SUB_ASSEMBLY_SFX_MAP":
                    SqlQuery = @"SELECT PM.PLANT_CD FROM TB_M_SUB_ASSEMBLY_SFX_MAP SFX
                              LEFT JOIN TB_M_SUB_ASSEMBLY_PART_MASTER SAP ON SAP.PK_ID = SFX.PK_ID_SUB_ASSEMBLY
                              LEFT JOIN TB_M_PLANT_MASTER PM ON PM.PK_ID = SAP.PK_ID_PLANT
                             WHERE SFX.PK_ID= " + pkId;
                    break;
            }
            int rc = SelectQuery(ref errorMessage, SqlQuery, ref tmpPlantDetails);
            if (tmpPlantDetails.Rows != null && tmpPlantDetails.Rows.Count > 0)
            {
                plantCode = tmpPlantDetails.Rows[0]["PLANT_CD"].ToString();
            }
            return plantCode;
        }

        private int? GetUserDivisionDetails(string TableName, decimal pkId)
        {
            string SqlQuery = string.Empty;
            string errorMessage = string.Empty;
            int? divisionCode = null;
            DataTable tmpDivisionDetails = new DataTable();
            switch (TableName)
            {

                //case "TB_M_ABNORMAL_CONDITION":
                //    SqlQuery = "SELECT DM.PK_ID_DIVISION FROM " + TableName + " TBM JOIN TB_M_DIVISION_MASTER DM ON TBM.PK_ID_DIVISION = DM.PK_ID WHERE TBM.PK_ID = " + pkId;
                //    break;
                /*case "TB_M_ABNORMAL_GROUP":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_ABNORMAL_GROUP SCM 
                                    JOIN TB_M_DIVISION_MASTER DM ON SCM.PK_ID_DIVISION = DM.PK_ID WHERE SCM.PK_ID = " + pkId;
                    break;*/
                case "TB_M_AREA_MAIN":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_AREA_MAIN SC   
                                    JOIN TB_M_DIVISION_MASTER DM ON SC.PK_ID_DIVISION = DM.PK_ID WHERE SC.PK_ID = " + pkId;
                    break;
                case "TB_M_AREA_MASTER":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_AREA_MASTER SC  
                                    JOIN TB_M_DIVISION_MASTER DM ON SC.PK_ID_DIVISION = DM.PK_ID WHERE SC.PK_ID = " + pkId;
                    break;
                case "TB_M_CHECK_ITEM_SFX_PR_MAP":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_CHECK_ITEM_SFX_PR_MAP IC 
                                    JOIN TB_M_DIVISION_MASTER DM ON IC.PK_ID_DIVISION = DM.PK_ID WHERE IC.PK_ID = " + pkId;
                    break;

                case "TB_M_CHKITEM_GR_ABNORML_CON_MAP":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_CHKITEM_GR_ABNORML_CON_MAP ICM 
                                    JOIN TB_M_DIVISION_MASTER DM ON ICM.PK_ID_DIVISION = DM.PK_ID WHERE ICM.PK_ID = " + pkId;
                    break;
                case "TB_M_INSP_CHECKITEM":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_INSP_CHECKITEM CACM 
                                    JOIN TB_M_DIVISION_MASTER DM ON CACM.PK_ID_DIVISION = DM.PK_ID WHERE CACM.PK_ID = " + pkId;
                    break;

                case "TB_M_INSP_CHECKITEM_PHOTOGRID":
                    SqlQuery = @"select DM.PK_ID from TB_M_INSP_CHECKITEM_PHOTOGRID ET
                                    left join TB_M_DIVISION_MASTER DM on ET.PK_ID_DIVISION = DM.PK_ID WHERE ET.PK_ID = " + pkId;
                    break;
                case "TB_M_INSP_CHKITEM_GRP_MAPPING":
                    SqlQuery = @"select DM.PK_ID from TB_M_INSP_CHKITEM_GRP_MAPPING GT
                                    left join TB_M_DIVISION_MASTER DM on GT.PK_ID_DIVISION = DM.PK_ID where GT.PK_ID = " + pkId;
                    break;
                case "TB_M_LOCATION_TYPE":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_LOCATION_TYPE KM
                                    left join TB_M_DIVISION_MASTER DM on KM.PK_ID_DIVISION = DM.PK_ID WHERE  KM.PK_ID = " + pkId;
                    break;
                case "TB_M_REASON_MASTER":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_REASON_MASTER MSM
                                    left join TB_M_DIVISION_MASTER DM on MSM.PK_ID_DIVISION = DM.PK_ID WHERE  MSM.PK_ID = " + pkId;
                    break;

                case "TB_M_SPEC_CHECKLIST_MASTER":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_SPEC_CHECKLIST_MASTER MSM
                                    left join TB_M_DIVISION_MASTER DM on MSM.PK_ID_DIVISION = DM.PK_ID WHERE  MSM.PK_ID = " + pkId;
                    break;
                case "TB_M_SPEC_CONDITION":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_SPEC_CONDITION MSM
                                    JOIN TB_M_SPEC_CHECKLIST_MASTER SCM ON MSM.PK_ID_SPEC_CHECKITEM = SCM.PK_ID
                                    left join TB_M_DIVISION_MASTER DM on SCM.PK_ID_DIVISION = DM.PK_ID WHERE  MSM.PK_ID = " + pkId;
                    break;
                case "TB_M_SPEC_CHECKLIST_MAPPING":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_SPEC_CHECKLIST_MAPPING SF
                              LEFT JOIN TB_M_DIVISION_MASTER DM ON SF.PK_ID_DIVISION = DM.PK_ID
                              where SF.PK_ID = " + pkId;
                    break;
                case "TB_M_RABBITCHASE_FAMILY":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_RABBITCHASE_FAMILY RF
                              LEFT JOIN TB_M_DIVISION_MASTER DM ON RF.PK_ID_DIVISION = DM.PK_ID
                              where RF.PK_ID = " + pkId;
                    break;
                case "TB_M_DEFINED_HENKATHEN":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_DEFINED_HENKATHEN DH
                             LEFT JOIN TB_M_DIVISION_MASTER DM ON DH.PK_ID_DIVISION = DM.PK_ID
                             WHERE DH.PK_ID= " + pkId;
                    break;
                case "TB_M_SCHEDULE":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_SCHEDULE SC
                             LEFT JOIN TB_M_DIVISION_MASTER DM ON SC.PK_ID_DIVISION = DM.PK_ID
                             WHERE SC.PK_ID= " + pkId;
                    break;
                case "TB_M_SUB_ASSEMBLY_PART_MASTER":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_SUB_ASSEMBLY_PART_MASTER SAC
                             LEFT JOIN TB_M_DIVISION_MASTER DM ON SAC.PK_ID_DIVISION = DM.PK_ID
                             WHERE SAC.PK_ID= " + pkId;
                    break;
                case "TB_M_SUB_ASSEMBLY_SFX_MAP":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_SUB_ASSEMBLY_SFX_MAP SFM
                                    JOIN TB_M_SUB_ASSEMBLY_PART_MASTER SAPM ON SFM.PK_ID_SUB_ASSEMBLY = SAPM.PK_ID
                                    left join TB_M_DIVISION_MASTER DM on SAPM.PK_ID_DIVISION = DM.PK_ID WHERE  SFM.PK_ID = " + pkId;
                    break;
                //case "TB_M_GROUP_MASTER":
                //    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_GROUP_MASTER GM
                //                 LEFT JOIN TB_M_DIVISION_MASTER DM ON GM.PK_ID_DIVISION = DM.PK_ID
                //                 WHERE GM.PK_ID= " + pkId;
                //    break;
                case "TB_M_PROCESS_GROUP_MAP":
                    SqlQuery = @"SELECT DM.PK_ID FROM TB_M_PROCESS_GROUP_MAP GM
                                 LEFT JOIN TB_M_DIVISION_MASTER DM ON GM.PK_ID_DIVISION = DM.PK_ID
                                 WHERE GM.PK_ID= " + pkId;

                    break;
            }
            int rc = SelectQuery(ref errorMessage, SqlQuery, ref tmpDivisionDetails);
            if (tmpDivisionDetails.Rows != null && tmpDivisionDetails.Rows.Count > 0)
            {
                int.TryParse(tmpDivisionDetails.Rows[0]["PK_ID"].ToString(), out int result);
                divisionCode = result;
            }
            return divisionCode;
        }
        private int? GetScheduleId(string TableName, decimal pkId,string action, ref string modification)
        {
            string SqlQuery = string.Empty;
            string Sqlnewquery = string.Empty;
            string query = string.Empty;
            string errorMessage = string.Empty;
            int? ScheduleId = null;
            DataTable scheduleDetails = new DataTable();
            DataTable Mapdetails = new DataTable();
            switch (TableName)
            {
                case "TB_M_CHECK_ITEM_SFX_PR_MAP":
                    SqlQuery = @"SELECT IC.START_SCHEDULE_PK_ID,IC.END_SCHEDULE_PK_ID FROM TB_M_CHECK_ITEM_SFX_PR_MAP IC WHERE IC.PK_ID = " + pkId;
                    break;
                case "TB_M_SPEC_CHECKLIST_MAPPING":
                    SqlQuery = @"SELECT SF.START_SCHEDULE_PK_ID,SF.END_SCHEDULE_PK_ID FROM TB_M_SPEC_CHECKLIST_MAPPING SF where SF.PK_ID = " + pkId;
                    break;
            }
            int rc = SelectQuery(ref errorMessage, SqlQuery, ref scheduleDetails);
            if (scheduleDetails.Rows != null && scheduleDetails.Rows.Count > 0)
            {
                string rowname = action == "Update" ? "END_SCHEDULE_PK_ID" : "START_SCHEDULE_PK_ID";
                int.TryParse(scheduleDetails.Rows[0][rowname].ToString(), out int result);
                query = "Where PK_ID=" + result;
                TB_M_SCHEDULE SCHEDULE = new TB_M_SCHEDULE();
                int rc1 = Select(ref errorMessage, query, ref SCHEDULE);
                if (rc1 < 0)
                {
                    log.Error("Error:" + errorMessage);
                }
                Sqlnewquery = @"
                            SELECT ISNULL((SELECT TOP 1 Activitystarted FROM (
                                    SELECT 1 AS Activitystarted FROM TB_M_CHECK_ITEM_SFX_PR_MAP 
                                        WHERE PK_ID_PROCESS = " + SCHEDULE.PK_ID_PROCESS + @" AND PK_ID_MODEL = " + SCHEDULE.PK_ID_MODEL + @" AND PK_ID_DIVISION = " + SCHEDULE.PK_ID_DIVISION + @" 
                                         AND (START_SCHEDULE_PK_ID > " + result + @" OR (END_SCHEDULE_PK_ID IS NOT NULL AND END_SCHEDULE_PK_ID > " + result + @"))
                                        UNION ALL
                                        SELECT 1 AS Activitystarted FROM TB_M_SPEC_CHECKLIST_MAPPING 
                                        WHERE PK_ID_PROCESS = " + SCHEDULE.PK_ID_PROCESS + @" AND PK_ID_MODEL = " + SCHEDULE.PK_ID_MODEL + @" AND PK_ID_DIVISION = " + SCHEDULE.PK_ID_DIVISION + @" 
                                         AND (START_SCHEDULE_PK_ID > " + result + @" OR (END_SCHEDULE_PK_ID IS NOT NULL AND END_SCHEDULE_PK_ID > " + result + @")
                                    ) )AS t),0) as Activitystarted";
                int rc2 = SelectQuery(ref errorMessage, Sqlnewquery, ref Mapdetails);
                if (rc2 < 0)
                {
                    log.Error("Error:" + errorMessage);
                }
                //ScheduleId = SCHEDULE.MOBILE_SYNCH_DATETIME!=null && SCHEDULE.MOBILE_SYNCH_DATETIME < DateTime.Now && Convert.ToInt32(Mapdetails.Rows[0]["Activitystarted"])==0?0:result;
                ScheduleId =  result;
                modification = SCHEDULE.MOBILE_SYNCH_DATETIME != null && SCHEDULE.MOBILE_SYNCH_DATETIME < DateTime.Now && Convert.ToInt32(Mapdetails.Rows[0]["Activitystarted"]) == 0 ? "Y" : "null";
            }
            return ScheduleId;
        }
    }
}
