using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleDefectAnalysisList
{
    [DataContract]
    public class GetVehicleDefectAnalysisListOP : OutputDto
    {
        [DataMember]
        public List<DefectsList> defectSummary { get; set; }

        [DataMember]
        public shopwise respWiseCount { get; set; }

        [DataMember]
        public List<string> plantValues { get; set; }

        [DataMember]
        public List<string> plantValues1 { get; set; }

        [DataMember]
        public List<DefectsWiseList> DefectWiseList { get; set; }

        [DataMember]
        public bool showDok { get; set; }

        [DataMember]
        public List<InputDates> rangeDates { get; set; }

        [DataMember]
        public List<RangeWiseList> rangeOutput { get; set; }

        [DataMember]
        public List<WeekDaysList> WeekOutput { get; set; }

        public GetVehicleDefectAnalysisListOP()
        {
            defectSummary = new List<DefectsList>();
            respWiseCount = new shopwise();
            plantValues = new List<string>();
            plantValues1 = new List<string>();
            DefectWiseList = new List<DefectsWiseList>();
            showDok = false;
            rangeDates = new List<InputDates>();
            rangeOutput = new List<RangeWiseList>();
            WeekOutput = new List<WeekDaysList>();
        }
    }

    public class DefectsList
    {
        public decimal PK_ID_VEHICLE { get; set; }
        public decimal PK_ID_DEFECT { get; set; }
        public decimal PK_ID_DEFECT_D { get; set; }
        public DateTime? DATE { get; set; }
        public string SHIFT { get; set; }
        public string BRAND { get; set; }
        public string VIN { get; set; }
        public string BODY_NO { get; set; }
        public string SUFFIX { get; set; }
        public string COLOR { get; set; }
        public string MODEL { get; set; }

        public string DEFECT_REG_LINE { get; set; }
        public string ISSUE_REG_TYPE { get; set; }
        public string INSP_CHECK_ITEM { get; set; }
        public string ABNORMAL_CONDITION { get; set; }
        public string ACTUAL_VALUE { get; set; }
        public string RANK { get; set; }
        public string SHOP { get; set; }
        public string AREA_MAIN { get; set; }
        public string SYSTEM_MAIN { get; set; }
        public string VEHICLEFUNCTION_MAIN { get; set; }
        public string Zone { get; set; }
        public string DEFECT_CATEGORY { get; set; }
        public string MFG_LINE { get; set; }
        public string MFG_PROCESS { get; set; }
        public string ONLINE { get; set; }
        public string OFFLINE { get; set; }
        public bool? KAKU { get; set; }
        public string PhotoPath { get; set; }
        public decimal DeclarationType { get; set; }
        public decimal rankNumber { get; set; }
        public decimal lineNumber { get; set; }
        public string DOK_Status { get; set; }
        public bool isClosed { get; set; }
        public bool? isManager { get; set; }

        public decimal PK_ID_CHECKITEM { get; set; }
        public decimal DECLARATION_TYPE { get; set; }

        public DefectsList()
        {
            PK_ID_VEHICLE = 0;
            PK_ID_DEFECT = 0;
            PK_ID_DEFECT_D = 0;
            VIN = string.Empty;
            BODY_NO = string.Empty;
            SUFFIX = string.Empty;
            COLOR = string.Empty;
            MODEL = string.Empty;
            BRAND = string.Empty;
            DEFECT_REG_LINE = string.Empty;
            ISSUE_REG_TYPE = string.Empty;
            INSP_CHECK_ITEM = string.Empty;
            ABNORMAL_CONDITION = string.Empty;
            RANK = string.Empty;
            SHOP = string.Empty;
            ONLINE = string.Empty;
            OFFLINE = string.Empty;
            KAKU = false;
            PhotoPath = string.Empty;
            Zone = string.Empty;
            DEFECT_CATEGORY = string.Empty;
            DeclarationType = 0;
            rankNumber = 0;
            lineNumber = 0;
            DOK_Status = "NO";
            isClosed = false;
            isManager = false;
            DATE = new DateTime();
            ACTUAL_VALUE = string.Empty;
            SHIFT = string.Empty;
            MFG_LINE = string.Empty;
            MFG_PROCESS = string.Empty;
            AREA_MAIN = string.Empty;
            SYSTEM_MAIN = string.Empty;
            VEHICLEFUNCTION_MAIN = string.Empty;
            PK_ID_CHECKITEM = 0;
            DECLARATION_TYPE = 0;
        }
    }

    public class shopwise
    {
        public List<string> shopName { get; set; }
        public List<string> Onlinevalue { get; set; }
        public List<string> Offlinevalue { get; set; }
        public List<string> dokValues { get; set; }
        public List<string> offlineVehicles { get; set; }

        public shopwise()
        {
            shopName = new List<string>();
            Onlinevalue = new List<string>();
            Offlinevalue = new List<string>();
            dokValues = new List<string>();
            offlineVehicles = new List<string>();
        }
    }

    public class DefectsWiseList
    {
        public DateTime? DATE { get; set; }
        public string SHIFT { get; set; }
        public string BRAND { get; set; }
        public string DEFECT_REG_LINE { get; set; }
        public string ISSUE_REG_TYPE { get; set; }
        public string INSP_CHECK_ITEM { get; set; }
        public string ABNORMAL_CONDITION { get; set; }
        public string RANK { get; set; }
        public string SHOP { get; set; }
        public string AREA_MAIN { get; set; }
        public string SYSTEM_MAIN { get; set; }

        public string VEHICLEFUNCTION_MAIN { get; set; }
        public string ZONE { get; set; }
        public string DEFECT_CATEGORY { get; set; }
        public string MFG_LINE { get; set; }
        public string MFG_PROCESS { get; set; }
        public int ONLINE_DPV { get; set; }
        public int OFFLINE_DPV { get; set; }
        public int TOTAL_DPV { get; set; }
        public List<decimal> PK_ID_DEFECT_D { get; set; }
        public string DOK_Status { get; set; }
        public decimal PK_ID_CHECKITEM { get; set; }
        public decimal DECLARATION_TYPE { get; set; }
        public DefectsWiseList()
        {
            DATE = new DateTime();
            SHIFT = string.Empty;
            DEFECT_REG_LINE = string.Empty;
            ISSUE_REG_TYPE = string.Empty;
            INSP_CHECK_ITEM = string.Empty;
            ABNORMAL_CONDITION = string.Empty;
            RANK = string.Empty;
            SHOP = string.Empty;
            ZONE = string.Empty;
            BRAND = string.Empty;
            DEFECT_CATEGORY = string.Empty;
            ONLINE_DPV = 0;
            OFFLINE_DPV = 0;
            TOTAL_DPV = 0;
            MFG_LINE = string.Empty;
            MFG_PROCESS = string.Empty;
            AREA_MAIN = string.Empty;
            SYSTEM_MAIN = string.Empty;
            VEHICLEFUNCTION_MAIN = string.Empty;
            PK_ID_DEFECT_D = new List<decimal>();
            DOK_Status = string.Empty;
            PK_ID_CHECKITEM = 0;
            DECLARATION_TYPE = 0;
        }
    }

    public class InputDates
    {
        public DateTime timeOne { get; set; }
        public DateTime timeTwo { get; set; }
        public string shift { get; set; }
        public DateTime date { get; set; }
        public InputDates()
        {
            timeOne = DateTime.Now;
            timeTwo = DateTime.Now;
            shift = string.Empty;
            date = DateTime.Now;
        }
    }

    public class RangeWiseList
    {
        public string BRAND { get; set; }
        public string INSP_CHECK_ITEM { get; set; }
        public string ISSUE_REG_TYPE { get; set; }

        public string DEFECT_REG_LINE { get; set; }
        public string ABNORMAL_CONDITION { get; set; }
        public string RANK { get; set; }
        public string SHOP { get; set; }
        public string ZONE { get; set; }
        public string DEFECT_CATEGORY { get; set; }

        public string DECLARATION_TYPE { get; set; }
        public string SHIFT { get; set; }
        public List<decimal> defCount { get; set; }
        public RangeWiseList()
        {
            INSP_CHECK_ITEM = string.Empty;
            ISSUE_REG_TYPE = string.Empty;
            DEFECT_REG_LINE = string.Empty;
            ABNORMAL_CONDITION = string.Empty;
            RANK = string.Empty;
            SHOP = string.Empty;
            ZONE = string.Empty;
            BRAND = string.Empty;
            DEFECT_CATEGORY = string.Empty;
            DECLARATION_TYPE = string.Empty;
            defCount = new List<decimal>();
        }
    }

    public class defCountList
    {
        public List<decimal> totalCount { get; set; }

        public defCountList()
        {
            totalCount = new List<decimal>();
        }
    }

    public class WeekDaysList
    {
        public string WeekStart { get; set; }

        public string WeekEnd { get; set; }

        public string WeekNo { get; set; }

        public List<string> WeekDays { get; set; }

        public WeekDaysList()
        {
            WeekDays = new List<string>();
            WeekStart = string.Empty;
            WeekNo = string.Empty;
            WeekEnd = string.Empty;
        }
    }
}
