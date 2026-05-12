using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    [DataContract]
    public class PostVehicleTransactionDetailsIP : InputDto
    {
        [DataMember]
        public string vehicleInfoCode { get; set; }
        [DataMember]
        public bool isReEntryConfirmed { get; set; }
        [DataMember]
        public bool isSingleDefect { get; set; }
        [DataMember]
        public int actionInitiated { get; set; }
        [DataMember]
        public string lineCode { get; set; }

        [DataMember]
        public string suffixCode { get; set; }
        [DataMember]
        public string colorCode { get; set; }
        [DataMember]
        public string bodyNo { get; set; }
        [DataMember]
        public string vehicleId { get; set; }
        [DataMember]
        public string vin { get; set; }

        [DataMember]
        public string paint { get; set; }
        [DataMember]
        public string manualCode { get; set; }
        [DataMember]
        public string katashikiCode { get; set; }
        [DataMember]
        public string ADM { get; set; }
        [DataMember]
        public string toe { get; set; }
        [DataMember]
        public string s_t { get; set; }
        [DataMember]
        public string drum { get; set; }
        [DataMember]
        public string brake { get; set; }
        [DataMember]
        public string opt1 { get; set; }
        [DataMember]
        public string opt2 { get; set; }

        [DataMember]
        public string createdBy { get; set; }
        [DataMember]
        public int kakuStatus { get; set; }
        [DataMember]
        public int dokStatus { get; set; } 
        [DataMember]
        public int SyncDataExpiryDays { get; set; }
        [DataMember]
        public DateTime createdDate { get; set; }

        [DataMember]
        public string DefectStatusChangeTo { get; set; }
        [DataMember]
        public string plant_code { get; set; }
        [DataMember]
        public string urn { get; set; }
        [DataMember]
        public decimal PK_ID_MODEL { get; set; }
        [DataMember]
        public int line_Id { get; set; }
        [DataMember]
        public int group_Id { get; set; }
        [DataMember]
        public int process_Id { get; set; }
        [DataMember]
        public bool is_Inline_Repair { get; set; }
        [DataMember]
        public bool is_Pending_Inspection { get; set; }
        [DataMember]
        public string Pk_id_division { get; set; }
        [DataMember]
        public string Pk_id_division_assy { get; set; }
        [DataMember]
        public int user_division_id { get; set; }
        [DataMember]
        public string user_shop_cd { get; set; }
        [DataMember]
        public int shiftId { get; set; }
        [DataMember]
        public bool isSubAssy { get; set; }
        [DataMember]
        public string marriage_Condition { get; set; }
        [DataMember]
        public string sub_Assy_Part_No { get; set; }
        [DataMember]
        public List<string> deviceToken { get; set; }
        [DataMember]
        public List<string> VIN { get; set; }
        [DataMember]
        public string Process_Name { get; set; }
        //[DataMember]
        //public decimal PK_ID_MODEL { get; set; }
        [DataMember]
        public string MODEL_CD { get; set; }
        [DataMember]
        public decimal PK_ID_SUB_ASSY_PART_MASTER { get; set; }




        public PostVehicleTransactionDetailsIP()
        {
            userId = string.Empty;
            source = string.Empty;
            deviceId = string.Empty;
            vehicleInfoCode = string.Empty;
            isReEntryConfirmed = false;
            isSingleDefect = false;
            actionInitiated = (int)Enumerators.VehicleScan.ActionInitiated.None;
            vehicleInfoCode = string.Empty;
            processCode = string.Empty;
            //modelCode = string.Empty;
            suffixCode = string.Empty;
            colorCode = string.Empty;
            bodyNo = string.Empty;
            vehicleId = string.Empty;
            vin = string.Empty;
            paint = string.Empty;
            ADM = string.Empty;
            toe = string.Empty;
            s_t = string.Empty;
            drum = string.Empty;
            brake = string.Empty;
            opt1 = string.Empty;
            opt2 = string.Empty;
            //expOrDom = string.Empty;
            //fuelType = string.Empty;
            //destination = string.Empty;
            //urn = string.Empty;
            //plantCode = string.Empty;
            //keyNo = string.Empty;
            createdBy = string.Empty;
            //assemblySequenceNo = 0;
            //BOETD = 0;
            kakuStatus = 0;
            dokStatus = 0;
            DefectStatusChangeTo = string.Empty;
            plant_code = string.Empty;
            urn = string.Empty;
            PK_ID_MODEL = 0;
            line_Id = 0;
            group_Id = 0;
            process_Id = 0;
            is_Inline_Repair = false;
            Pk_id_division=string.Empty;
            Pk_id_division_assy=string.Empty;   
            user_division_id = 0;
            user_shop_cd = string.Empty;
            shiftId = 0;
            isSubAssy = false;
            marriage_Condition = string.Empty;
            sub_Assy_Part_No = string.Empty;
            deviceToken = new List<string>();
            VIN = new List<string>();
            Process_Name = string.Empty;
            katashikiCode=string.Empty;
            //PK_ID_MODEL = 0;
            MODEL_CD = string.Empty;
            is_Pending_Inspection = false;
            PK_ID_SUB_ASSY_PART_MASTER = 0;


        }
    
    }
    [DataContract]
    public class HenkatenDetails
    {
        [DataMember]
        public int PK_ID_PROCESS { get; set; }
        [DataMember]
        public string HENKATEN_NAME { get; set; }
        [DataMember]
        public int PK_ID_CATEGORY { get; set; }
        [DataMember]
        public int PK_ID_CONDITION { get; set; }
        [DataMember]
        public string HENKATEN_ACTION { get; set; }
        [DataMember]
        public string HENKATEN_DESCRIPTION { get; set; }
        [DataMember]
        public int SELECTED_CRITERIA { get; set; }
        [DataMember]
        public string SELECTED_TYPES { get; set; }
        [DataMember]
        public byte[] HENKATEN_IMAGE_IN_BYTE { get; set; }
        [DataMember]
        public List<decimal> PK_ID_SUFFIX { get; set; }
        [DataMember]
        public List<string> ColorCode { get; set; }
        [DataMember]
        public bool IsPredefinedHenkaten { get; set; }
        public HenkatenDetails()
        {
            PK_ID_PROCESS = 0;
            HENKATEN_NAME = string.Empty;
            PK_ID_CATEGORY = 0;
            PK_ID_CONDITION = 0;
            HENKATEN_ACTION = string.Empty;
            HENKATEN_DESCRIPTION = string.Empty;
            SELECTED_CRITERIA = 0;
            SELECTED_TYPES = string.Empty;
            HENKATEN_IMAGE_IN_BYTE = null;
            PK_ID_SUFFIX = new List<decimal>();
            ColorCode = new List<string>();  
            IsPredefinedHenkaten = false;
        }
    }
    public class VehicleTransactionSubMethodIP
    {
        public TB_R_VEHICLE tbrVehDtls { get; set; }
        public TB_M_PROCESS_MASTER tbmProcessDtls { get; set; }
        public List<TB_R_VEH_ENTRY_COUNT> EntryCountLists { get; set; }
        public TB_R_VEH_ENTRY_COUNT tmpEntryCount { get; set; }
        public TB_M_LINE_MASTER tbLineDtl { get; set; }
        public bool isReEntryConfirmed { get; set; }
        public string vehicleInfoCode { get; set; }
        public string lineCode { get; set; }
        public string DefectStatusChangeTo { get; set; }
        public bool isSubAssy { get; set; }

        public VehicleTransactionSubMethodIP()
        {
            tbmProcessDtls = new TB_M_PROCESS_MASTER();
            EntryCountLists = new List<TB_R_VEH_ENTRY_COUNT>();
            tbrVehDtls = new TB_R_VEHICLE();
            tmpEntryCount = new TB_R_VEH_ENTRY_COUNT();
            isReEntryConfirmed = false;
            vehicleInfoCode = string.Empty;
            lineCode = string.Empty;
            DefectStatusChangeTo = string.Empty;
            tbLineDtl = new TB_M_LINE_MASTER();
            isSubAssy = false;
        }
    }
}
