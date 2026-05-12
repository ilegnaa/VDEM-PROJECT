using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionWebVehicleDetailOP : OutputDto
    {
        [DataMember]
        public TB_R_VEHICLE vehicleDetail { get; set; }

        [DataMember]
        public int totalIssuesIdentified { get; set; }

        [DataMember]
        public int reoccurDefects { get; set; }

        [DataMember]
        public int notaDefect { get; set; }

        [DataMember]
        public int confirmedOk { get; set; }

        [DataMember]
        public int totalDefects { get; set; }

        [DataMember]
        public int ConfirmationPending { get; set; }

        [DataMember]
        public int Defects { get; set; }

        [DataMember]
        public int Declare { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> defectRankMaster { get; set; }

        [DataMember]
        public List<DEFECT_RANK> defectRankSummary { get; set; }

        [DataMember]
        public List<DEFECT_RESP> defectRespSummary { get; set; }

        [DataMember]
        public List<LINE_MASTER> lineMasterSummary { get; set; }

        [DataMember]
        public List<VEH_DEFECT> vehDefect { get; set; }

        [DataMember]
        public List<PROCESSDATA> PendingProcessList { get; set; }

        [DataMember]
        public List<COMPLETIONDATA> ProcessStatus { get; set; }

        [DataMember]
        public string LineName { get; set; }

        [DataMember]
        public List<DiviOpenDefectsData> OPEN_DEFECTS { get; set; }

        public GetTransactionWebVehicleDetailOP()
        {
            vehicleDetail = new TB_R_VEHICLE();
            totalIssuesIdentified = 0;
            reoccurDefects = 0;
            notaDefect = 0;
            confirmedOk = 0;
            totalDefects = 0;
            ConfirmationPending = 0;
            Defects = 0;
            Declare = 0;
            defectRankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            PendingProcessList = new List<PROCESSDATA>();
            ProcessStatus = new List<COMPLETIONDATA>();
            OPEN_DEFECTS = new List<DiviOpenDefectsData>();

        }
    }

    public class DiviOpenDefectsData
    {
        public int DivisionId { get; set; }
        public bool IS_OPEN_DEFECTS { get; set; }
        public DiviOpenDefectsData()
        {
            DivisionId = 0;
            IS_OPEN_DEFECTS = false;
        }
    }

    public class PROCESSDATA
    {
        public long SLNO { get; set; }
        public string PROCESS_NAME { get; set; }
        public string STATUS { get; set; }
        public string SCANNED_BY { get; set; }

        public PROCESSDATA()
        {
            SLNO = 0;
            PROCESS_NAME = string.Empty;
            STATUS = string.Empty;
            SCANNED_BY = string.Empty;
        }
    }

    public class COMPLETIONDATA
    {
        public long LINEID { get; set; }
        public string PENDING_PROCESS_COUNT { get; set; }
        public string PENDING_DEFECT_COUNT { get; set; }
        public string BYPASS_COUNT { get; set; }
        public string MANDATORY_PENDING_PROCESS_COUNT { get; set; }
        public string NONMANDATORY_PENDING_PROCESS_COUNT { get; set; }

        public COMPLETIONDATA()
        {
            LINEID = 0;
            PENDING_PROCESS_COUNT = string.Empty;
            PENDING_DEFECT_COUNT = string.Empty;
            BYPASS_COUNT = string.Empty;
            MANDATORY_PENDING_PROCESS_COUNT = string.Empty;
            NONMANDATORY_PENDING_PROCESS_COUNT = string.Empty;
        }
    }

    public class DEFECT_RANK
    {
        public string rankname { get; set; }
        public int defectsRegistered { get; set; }
        public int declarationRegistered { get; set; }
        public int reconfirmPending { get; set; }
        public int closed { get; set; }
    }

    public class DEFECT_RESP
    {
        public string respname { get; set; }
        public int defectsRegistered { get; set; }
        public int declarationRegistered { get; set; }
        public int reconfirmPending { get; set; }
        public int closed { get; set; }
    }

    public class LINE_MASTER
    {
        public string linename { get; set; }
        public int defectsRegistered { get; set; }
        public int declarationRegistered { get; set; }
        public int reconfirmPending { get; set; }
        public int closed { get; set; }
    }

    public class VEH_DEFECT
    {
        public decimal PK_ID { get; set; }
        public decimal PK_ID_CHEKITEM_GR_ABR_CON { get; set; }
        public decimal PK_ID_SPEC_CHECK_ITEM_MAP { get; set; }
        public decimal PK_ID_SELECTED_SPEC_CON { get; set; }
        public decimal PK_ID_VEHICLE { get; set; }
        public decimal PK_ID_PROCESS { get; set; }
        public string PROCESS_NAME { get; set; }
        public string LINE_NAME { get; set; }
        public string DEFECT_NO { get; set; }
        public decimal DECLARATION_TYPE { get; set; }
        public decimal DEFECT_SOURCE { get; set; }
        public string VEHICLE_AREA { get; set; }
        public string INSPECTION_CHECK_ITEM { get; set; }
        public string ABNORMILITY_CONDITION { get; set; }
        public string ACTUAL_VALUE { get; set; }
        public string DEFECT_PHOTO_PATH { get; set; }
        public string DEFECT_RANK { get; set; }
        public string DEFECT_PROIRITY { get; set; }
        public string DEFECT_RESP_SHOP { get; set; }
        public string DEFECT_CATAGORY { get; set; }
        public string DEFECT_DESCRIPTION { get; set; }
        public string INSPECTION_DEPT { get; set; }
        public string PROCESS_CD { get; set; }
        public bool IS_CLOSED { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public string UPDATE_BY { get; set; }
        public DateTime UPDATE_DATE { get; set; }
        public decimal PK_ID_AREA { get; set; }
        public decimal VEHICLE_ENTRY { get; set; }
        public bool IS_REOCCURED { get; set; }
        public decimal PK_ID_REASON { get; set; }
        public string STANDARD_CONDITION { get; set; }
    }
}
