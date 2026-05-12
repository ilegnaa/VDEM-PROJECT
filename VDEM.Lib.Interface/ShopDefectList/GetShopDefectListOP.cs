using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ShopDefectList
{
    [DataContract]
    public class GetShopDefectListOP : OutputDto
    {
        [DataMember]
        public List<defectList> defectList { get; set; }
        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> DefectRespMaster { get; set; }
        [DataMember]
        public List<int> tmpShopWiseTotalDpv { get; set; }
        [DataMember]
        public List<int> tmpShopWiseDefectRepaired { get; set; }
        [DataMember]
        public List<int> tmpShopWiseRepairPending { get; set; }
        [DataMember]
        public List<int> tmpShopWiseDefctsOutFlow { get; set; }
        [DataMember]
        public decimal inspRepairedDefect { get; set; }
        [DataMember]
        public decimal decRepairedDefect { get; set; }
        [DataMember]
        public decimal totalRepairedDefect { get; set; }
        [DataMember]
        public decimal inspRepairPending { get; set; }
        [DataMember]
        public decimal decRepairPending { get; set; }
        [DataMember]
        public decimal totalRepairPending { get; set; }
        [DataMember]
        public int inspDefOutFlow { get; set; }
        [DataMember]
        public int decDefcOutFlow { get; set; }
        [DataMember]
        public int totalDefOutFlow { get; set; }
        [DataMember]
        public int uniqueOutFlowVeh { get; set; }
        [DataMember]
        public int uniqueVeh { get; set; }
        [DataMember]
        public decimal offlineVeh { get; set; }
        [DataMember]
        public int zeroDefectVeh { get; set; }


        public GetShopDefectListOP()
        {
            defectList = new List<defectList>();
            DefectRespMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            tmpShopWiseTotalDpv = new List<int>();
            tmpShopWiseDefectRepaired = new List<int>();
            tmpShopWiseRepairPending = new List<int>();
            tmpShopWiseDefctsOutFlow = new List<int>();
            inspRepairedDefect = 0;
            decRepairedDefect = 0;
            totalRepairedDefect = 0;
            inspRepairPending = 0;
            decRepairPending = 0;
            totalRepairPending = 0;
            inspDefOutFlow = 0;
            decDefcOutFlow = 0;
            totalDefOutFlow = 0;
            uniqueOutFlowVeh = 0;
            uniqueVeh = 0;
            offlineVeh = 0;
            zeroDefectVeh = 0;
        }
    }

    public class defectList
    {
        public string DATE { get; set; }
        public string Shift { get; set; }
        public string BRAND { get; set; }
        public string VIN_NUMBER { get; set; }
        public string BODY_NO { get; set; }
        public string ASSEMBLY_NO { get; set; }
        public string SUFFIX { get; set; }
        public string COLOR { get; set; }
        public string DEFECT_REG_SHOP { get; set; }
        public string DEFECT_REG_LINE { get; set; }
        public string ISSUE_REG_TYPE { get; set; }
        public string INSP_CHECK_ITEM { get; set; }
        public string ABNORMAL_CONDITION { get; set; }
        public string ACTUAL_VALUE { get; set; }
        public string RANK { get; set; }
        public string RESP_SHOP { get; set; }
        public string AREA_MAIN { get; set; }
        public string ZONE { get; set; }
        public string DEFECT_CATEGORY { get; set; }
        public string MFG_LINE { get; set; }
        public string MFG_PROCESS { get; set; }
        public int REPAIRED_DPV { get; set; }
        public int REPAIR_PENDING_DPV { get; set; }
        public int TOTAL_DPV { get; set; }
        public int IS_CLOSED { get; set; }
        public int IS_VEHICLE_IN_ASSY { get; set; }
        public int PK_ID_DEFECT_RESP_SHOP { get; set; }
        public string KAKU { get; set; }
        public int IS_VEHICLE_IN_QI { get; set; }
        public string QI { get; set; }
        public string VEHICLE_MANUAL_CODE { get; set; }
        public string DEFECT_DESCRIPTION { get; set; }
        public bool? isManager { get; set; }
        public decimal PK_ID_VEHICLE { get; set; }
        public decimal? PK_ID_DEFECT_D { get; set; }
        public decimal PK_ID_DEFECT_H { get; set; }
        public decimal DECLARATION_TYPE { get; set; }
        public string REINSPECTION_DECISION { get; set; }
        public defectList()
        {
            BRAND = string.Empty;
            VIN_NUMBER = string.Empty;
            BODY_NO = string.Empty;
            ASSEMBLY_NO = string.Empty;
            SUFFIX = string.Empty;
            COLOR = string.Empty;
            DEFECT_REG_SHOP = string.Empty;
            DEFECT_REG_LINE = string.Empty;
            ISSUE_REG_TYPE = string.Empty;
            INSP_CHECK_ITEM = string.Empty;
            ABNORMAL_CONDITION = string.Empty;
            ACTUAL_VALUE = string.Empty;
            RANK = string.Empty;
            RESP_SHOP = string.Empty;
            REPAIRED_DPV = 0;
            REPAIR_PENDING_DPV = 0;
            TOTAL_DPV = 0;
            IS_CLOSED = 0;
            IS_VEHICLE_IN_ASSY = 0;
            PK_ID_DEFECT_RESP_SHOP = 0;
            KAKU = string.Empty;
            IS_VEHICLE_IN_QI = 0;
            QI = string.Empty;
            VEHICLE_MANUAL_CODE = string.Empty;
            DEFECT_DESCRIPTION=string.Empty;
            isManager = false;
            PK_ID_VEHICLE = 0;
            PK_ID_DEFECT_D = 0;
            PK_ID_DEFECT_H = 0;
            DECLARATION_TYPE = 0;
            REINSPECTION_DECISION = string.Empty;
        }
    }

    public class bodyWiseDefectList
    {
        public string BRAND { get; set; }
        public string VIN_NUMBER { get; set; }
        public string BODY_NO { get; set; }
        public string ASSEMBLY_NO { get; set; }
        public string SUFFIX { get; set; }
        public string COLOR { get; set; }
        public string DEFECT_REG_SHOP { get; set; }
        public string DEFECT_REG_LINE { get; set; }
        public string ISSUE_REG_TYPE { get; set; }
        public string INSP_CHECK_ITEM { get; set; }
        public string ABNORMAL_CONDITION { get; set; }
        public string RANK { get; set; }
        public string RESP_SHOP { get; set; }
        public int REPAIRED_DPV { get; set; }
        public int REPAIR_PENDING_DPV { get; set; }
        public int TOTAL_DPV { get; set; }
        public int IS_CLOSED { get; set; }
        public int IS_VEHICLE_IN_ASSY { get; set; }
        public int IS_VEHICLE_IN_QI { get; set; }
        public int PK_ID_DEFECT_RESP_SHOP { get; set; }


        public bodyWiseDefectList()
        {
            BRAND = string.Empty;
            VIN_NUMBER = string.Empty;
            BODY_NO = string.Empty;
            ASSEMBLY_NO = string.Empty;
            SUFFIX = string.Empty;
            COLOR = string.Empty;
            DEFECT_REG_SHOP = string.Empty;
            DEFECT_REG_LINE = string.Empty;
            ISSUE_REG_TYPE = string.Empty;
            INSP_CHECK_ITEM = string.Empty;
            ABNORMAL_CONDITION = string.Empty;
            RANK = string.Empty;
            RESP_SHOP = string.Empty;
            REPAIRED_DPV = 0;
            REPAIR_PENDING_DPV = 0;
            TOTAL_DPV = 0;
            IS_CLOSED = 0;
            IS_VEHICLE_IN_ASSY = 0;
            IS_VEHICLE_IN_QI = 0;
            PK_ID_DEFECT_RESP_SHOP = 0;
        }
    }

}
