using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionWebDetailOP : OutputDto
    {
        [DataMember]
        public TB_R_VEHICLE vehicleDetail { get; set; }

        [DataMember]
        public string defectReportURL { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> respMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_INSP_CHECKITEM> checkItemMaster { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specItemMaster { get; set; }

        [DataMember]
        public List<TB_M_RE_INSPECTION_LOC_MASTER> reinspMaster { get; set; }

        [DataMember]
        public List<REASON_MASTER> reasonMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> rankMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_CATAGORY_MASTER> categoryMaster { get; set; }

        [DataMember]
        public List<Tuple<decimal, decimal>> vehicleEntry { get; set; }

        [DataMember]
        public List<TB_M_ABNORMAL_CONDITION> abnormalCondition { get; set; }

        [DataMember]
        public List<TB_M_AREA_MAIN> areaMain { get; set; }

        [DataMember]
        public List<TB_M_AREA_MASTER> areaElement { get; set; }

        [DataMember]
        public List<TB_M_ZONE_MASTER> zoneMaster { get; set; }

        [DataMember]
        public bool isVehKaku { get; set; }

        [DataMember]
        public bool isExportVehicle { get; set; }

        [DataMember]
        public bool isCngVehicle { get; set; }

        [DataMember]
        public string passCode { get; set; }

        [DataMember]
        public  List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }
        [DataMember]
        public bool isHenkaten { get; set; }

        [DataMember]
        public List<TB_M_USER_MASTER> userMaster { get; set; }

        [DataMember]
        public List<TB_M_SUB_ASSEMBLY_PART_MASTER> subassydetail { get; set; }

        [DataMember]
        public List<TB_M_LINE_SFX_MAP> linesfxmap { get; set; }

        [DataMember]
        public TB_M_MODEL_MASTER model { get; set; }

        [DataMember]
        public List<SubAssemblyDetailInfo> subAssyDetailsList { get; set; }

        [DataMember]
        public bool IshenkatenDefects { get; set; }
        [DataMember]
        public List<TB_M_LINE_PITCH_MASTER> LinepitchData { get; set; }
        [DataMember]
        public string brandname { get; set; }

        public GetTransactionWebDetailOP()
        {
            vehicleDetail = new TB_R_VEHICLE();
            defectReportURL = string.Empty;
            lineMaster = new List<TB_M_LINE_MASTER>();
            respMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            checkItemMaster = new List<TB_M_INSP_CHECKITEM>();
            specItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            reinspMaster = new List<TB_M_RE_INSPECTION_LOC_MASTER>();
            reasonMaster = new List<REASON_MASTER>();
            rankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            categoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            vehicleEntry = new List<Tuple<decimal, decimal>>();
            abnormalCondition = new List<TB_M_ABNORMAL_CONDITION>();
            areaMain = new List<TB_M_AREA_MAIN>();
            areaElement = new List<TB_M_AREA_MASTER>();
            zoneMaster = new List<TB_M_ZONE_MASTER>();
            isVehKaku = false;
            isExportVehicle = false;
            isCngVehicle = false;
            passCode = string.Empty;
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            isHenkaten = false;
            userMaster = new List<TB_M_USER_MASTER>();
            subassydetail = new List<TB_M_SUB_ASSEMBLY_PART_MASTER>();
            linesfxmap = new List<TB_M_LINE_SFX_MAP>();
            model = new TB_M_MODEL_MASTER();
            subAssyDetailsList = new List<SubAssemblyDetailInfo>();
            IshenkatenDefects = false;
            LinepitchData = new List<TB_M_LINE_PITCH_MASTER>();
            brandname = string.Empty;
        }
    }

    public class REASON_MASTER
    {
        public decimal PK_ID { get; set; }
        public string REASON { get; set; }
        public decimal PK_ID_DEFECT_RESPONSIBILITY { get; set; }
        public string DEFECT_RESP_SHOP_NAME { get; set; }

        public REASON_MASTER()
        {
            PK_ID = 0;
            PK_ID_DEFECT_RESPONSIBILITY = 0;
            REASON = string.Empty;
            DEFECT_RESP_SHOP_NAME = string.Empty;
        }
    }
    public class SubAssemblyDetailInfo
    {
        public decimal PK_ID { get; set; }
        public decimal PK_ID_PROCESS { get; set; }
        public bool IsMarriageProcess { get; set; }

        public SubAssemblyDetailInfo()
        {
            PK_ID = 0;
            PK_ID_PROCESS = 0;
            IsMarriageProcess = false;
        }
    }
}