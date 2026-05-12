using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleDefectAnalysisList
{
    [DataContract]
    public class GetVehicleDefectAnalysisListIP : InputDto
    {
        [DataMember]
        public string plantId { get; set; }

        [DataMember]
        public string areaPKId { get; set; }

        [DataMember]
        public string modelID { get; set; }

        [DataMember]
        public string Shift { get; set; }

        [DataMember]
        public string shift { get; set; }

        [DataMember]
        public string Date { get; set; }


        [DataMember]
        public string FromDate { get; set; }


        [DataMember]
        public string ToDate { get; set; }

        [DataMember]
        public string year { get; set; }

        [DataMember]
        public string toDate { get; set; }

        [DataMember]
        public string brand { get; set; }

        [DataMember]
        public string suffix { get; set; }

        [DataMember]
        public string manual { get; set; }

        [DataMember]
        public string color { get; set; }

        [DataMember]
        public string area { get; set; }

        [DataMember]
        public string model { get; set; }

        [DataMember]
        public string zone { get; set; }


        [DataMember]
        public string categoryName { get; set; }

        [DataMember]
        public string decisionType { get; set; }

        [DataMember]
        public string rankName { get; set; }

        [DataMember]
        public string qtrId { get; set; }

        [DataMember]
        public string lineId { get; set; }

        [DataMember]
        public string divisionId { get; set; }
        [DataMember]
        public string DpvType { get; set; }

        [DataMember]
        public string resp { get; set; }

        [DataMember]
        public bool format { get; set; }

        [DataMember]
        public bool ReportType { get; set; }

        [DataMember]
        public bool isVin { get; set; }

        [DataMember]
        public bool isMultiComb { get; set; }

        [DataMember]
        public bool isBody { get; set; }

        [DataMember]
        public bool isDesc { get; set; }

        [DataMember]
        public bool isManager { get; set; }

        [DataMember]
        public bool isDescBodyWise { get; set; }

        [DataMember]
        public string Vin { get; set; }

        [DataMember]
        public string BodyNo { get; set; }

        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public string Engine { get; set; }
        [DataMember]
        public string Transmission { get; set; }

        [DataMember]
        public string Drive { get; set; }
        [DataMember]
        public string Handle { get; set; }
        [DataMember]
        public string Fuel { get; set; }
        [DataMember]
        public string Grade { get; set; }
        [DataMember]
        public string Destination { get; set; }
        [DataMember]
        public string Emission { get; set; }


        [DataMember]
        public string Function { get; set; }
        [DataMember]
        public string system { get; set; }

        [DataMember]
        public string dokType { get; set; }

        [DataMember]
        public List<string> SuffixIDS { get; set; }
        [DataMember]
        public List<string> ModelIds { get; set; }

        [DataMember]
        public List<string> ipDates { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<LinkSufBrd> linkSfx { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> respMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> rankMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_AREA_MASTER> areaMaster { get; set; }
        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }
        [DataMember]
        public List<TB_M_CALENDER_MASTER> calenderMaster { get; set; }
        [DataMember]
        public List<TB_M_SHIFT_TIMING_MASTER> shifttimingMaster { get; set; }
        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string PlantCode { get; set; }

        [DataMember]
        public int DivisionId { get; set; }
        public GetVehicleDefectAnalysisListIP()
        {
            plantId = string.Empty;
            areaPKId = string.Empty;
            modelID = string.Empty;
            Shift = string.Empty;
            shift = string.Empty;
            Date = string.Empty;
            FromDate = string.Empty;
            ToDate = string.Empty;
            toDate = string.Empty;
            brand = string.Empty;
            suffix = string.Empty;
            manual = string.Empty;
            color = string.Empty;
            area = string.Empty;
            model = string.Empty;
            zone = string.Empty;
            categoryName = string.Empty;
            decisionType = string.Empty;
            rankName = string.Empty;
            qtrId = string.Empty;
            lineId = string.Empty;
            divisionId = string.Empty;
            DpvType = string.Empty;
            resp = string.Empty;
            format = false;
            isVin = false;
            isMultiComb = false;
            isBody = false;
            isDesc = false;
            isManager = false;
            isDescBodyWise = false;
            ReportType = false;
            Vin = string.Empty;
            BodyNo = string.Empty;
            Description = string.Empty;
            Engine = string.Empty;
            Transmission = string.Empty;
            Drive = string.Empty;
            Handle = string.Empty;
            Fuel = string.Empty;
            Grade = string.Empty;
            Destination = string.Empty;
            Emission = string.Empty;
            Function = string.Empty;
            system = string.Empty;
            dokType = string.Empty;
            SuffixIDS = new List<string>();
            ModelIds = new List<string>();
            ipDates = new List<string>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            linkSfx = new List<LinkSufBrd>();
            respMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            rankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            areaMaster = new List<TB_M_AREA_MASTER>();
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
            applicationPath = string.Empty;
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
            PlantCode = string.Empty;
            DivisionId = 0;
        }

        public class LinkSufBrd
        {
            public string SuffixCd { get; set; }
            public string BrandName { get; set; }
            public LinkSufBrd()
            {
                SuffixCd = string.Empty;
                BrandName = string.Empty;
            }
        }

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
    }

    public class calender
    {
        public DateTime FROM_DATE { get; set; }
        public DateTime TO_DATE { get; set; }
        public string PK_ID_SHIFT_TIMING { get; set; }
        public string PK_ID_SHIFT { get; set; }
        public string SHIFT_NAME { get; set; }

        public calender()
        {
            FROM_DATE = DateTime.Now;
            TO_DATE = DateTime.Now;
            PK_ID_SHIFT_TIMING = string.Empty;
            PK_ID_SHIFT = string.Empty;
            SHIFT_NAME = string.Empty;
        }

    }

    public class tupleDateandVeh
    {
        public DateTime? DOK_DATE { get; set; }
        public decimal PK_ID_VEH { get; set; }

        public tupleDateandVeh()
        {
            DOK_DATE = DateTime.Now;
            PK_ID_VEH = 0;
        }

    }
}
