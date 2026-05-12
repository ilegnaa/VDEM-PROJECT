using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Interface.DefectDetails;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.Interface.VehicleInspection
{
    [DataContract]
    public class PostInspectionDefectsDetailsIP : InputDto
    {
        [DataMember]
        public string vehicleVIN { get; set; }
        [DataMember]
        public int shiftId { get; set; }
        [DataMember]
        public decimal prblmSrcId { get; set; }
        [DataMember]
        public decimal checkItemId { get; set; }
        [DataMember]
        public decimal applicable_id { get; set; }
        [DataMember]
        public decimal areaId { get; set; }
        [DataMember]
        public decimal specCheckItemMapId { get; set; }
        [DataMember]
        public string lineCode { get; set; }
        [DataMember]
        public int defectSource { get; set; }
        [DataMember]
        public string applicationPath { get; set; }
        [DataMember]
        public string defectImagePath { get; set; }
        [DataMember]
        public int scanHistoryId { get; set; }
       
        [DataMember]
        public List<QholdDetails> qHoldInspectionDetails { get; set; }

        [DataMember]
        public bool isPendingInspection { get; set; }
        [DataMember]
        public bool isSkipInspection { get; set; }
        [DataMember]
        public List<DefectInfo> defects { get; set; }
        [DataMember]
        public List<CheckItemDetails> areaInspectionDetails { get; set; }
        [DataMember]
        public List<SpecificationDetails> specInspectionDetails { get; set; }
        [DataMember]
        public List<PendingAreaInspectionDetails> pendingAreaInspectionDetails { get; set; }
        [DataMember]
        public List<SpecificationDetails> specFamilyInspectionDetails { get; set; }
        [DataMember]
        public List<PendingSpecInspectionDetails> pendingSpecInspectionDetails { get; set; }
        [DataMember]
        public string Inspection_Decision { get; set; }
        [DataMember]
        public string DefectshopCode { get; set; }
        [DataMember]
        public int DivisionId { get; set; }
        [DataMember]
        public bool IsDeclaredDefectsFromShop { get; set; }
        [DataMember]
        public bool IsRabbitChaseFamily { get; set; }
        [DataMember]
        public string Next_RC_ProcessCode { get; set; }
        [DataMember]
        public string sub_Assy_Part_No { get; set; }
        [DataMember]
        public bool isSubAssy { get; set; }
        [DataMember]
        public bool is_Inline_Repair { get; set; }
        [DataMember]
        public bool is_Inspection_Not_Managed { get; set; }
        [DataMember]
        public List<string> deviceToken { get; set; }
        [DataMember]
        public List<string> deviceTokenS { get; set; }
        [DataMember]
        public decimal QIdivisionId { get; set; }
        [DataMember]
        public List<SubAssyMarriageDefectDetails> subAssyMarriageDefects { get; set; }
        [DataMember]
        public List<SubAssyMarriagePendingDetails> subAssyMarriagePendingDefects { get; set; }
        [DataMember]
        public bool IsFromInlineRepair { get; set; }
        [DataMember]
        public int SyncDataExpiryDays { get; set; }
        [DataMember]
        public bool IsMobileSyncPending { get; set; }
        [DataMember]
        public decimal QHolddivisionId { get; set; }

        [DataMember]
        public string Process_Name { get; set; }

        [DataMember]
        public bool Pending_Notification { get; set; }

        [DataMember]
        public bool critical_Notification { get; set; }
        
        [DataMember]
        public string user_shop_cd { get; set; }

        [DataMember]
        public decimal QrLineCode { get; set; }

        [DataMember]
        public int KakuInspection { get; set; }
        public PostInspectionDefectsDetailsIP()
        {
            vehicleVIN = string.Empty;
            areaId = 0;
            specCheckItemMapId = 0;
            userId = string.Empty;
            processCode = string.Empty;
            scanHistoryId = 0;
            isPendingInspection = false;
            defectSource = (int)Enumerators.VehicleInspection.DefectSource.WebDeclared;
            defects = new List<DefectInfo>();
            qHoldInspectionDetails = new List<QholdDetails>();
            areaInspectionDetails = new List<CheckItemDetails>();
            specInspectionDetails = new List<SpecificationDetails>();
            specFamilyInspectionDetails = new List<SpecificationDetails>();
            pendingAreaInspectionDetails = new List<PendingAreaInspectionDetails>();
            pendingSpecInspectionDetails = new List<PendingSpecInspectionDetails>();
            Inspection_Decision = string.Empty;
            DefectshopCode = string.Empty;
            DivisionId = 0;
            IsDeclaredDefectsFromShop = false;
            IsRabbitChaseFamily = false;
            Next_RC_ProcessCode = string.Empty;
            sub_Assy_Part_No = string.Empty;
            isSubAssy = false;
            is_Inline_Repair = false;
            isSkipInspection = false;
            is_Inspection_Not_Managed = false;
            deviceToken = new List<string>();
            QIdivisionId = 0;
            subAssyMarriageDefects = new List<SubAssyMarriageDefectDetails>();
            subAssyMarriagePendingDefects = new List<SubAssyMarriagePendingDetails> { };
            IsFromInlineRepair = false;
            QHolddivisionId = 0;
            SyncDataExpiryDays = 0;
            IsMobileSyncPending = false;
            Process_Name = string.Empty;
            Pending_Notification = false;
            critical_Notification = false;
            user_shop_cd = string.Empty;
            QrLineCode = 0;
        }
    }
    [DataContract]
    public class PendingAreaInspectionDetails
    {
        [DataMember]
        public int areaId { get; set; }
        [DataMember]
        public int reasonId { get; set; }
        [DataMember]
        public int declarationType { get; set; }
        [DataMember]
        public int isClosed { get; set; }
        public PendingAreaInspectionDetails()
        {
            areaId = 0;
            reasonId = 0;
            declarationType = (int)Enumerators.VehicleInspection.DeclarationType.PendingAreaInspection;
            isClosed = (int)Enumerators.VehicleInspection.DefectStatus.NotClosed;
        }
    }
    [DataContract]
    public class PendingSpecInspectionDetails
    {
        [DataMember]
        public int specId { get; set; }
        [DataMember]
        public string defectDescription { get; set; }
        [DataMember]
        public int declarationType { get; set; }
        [DataMember]
        public int isClosed { get; set; }
        [DataMember]
        public int reasonId { get; set; }
        [DataMember]
        public int PROCESS_ID { get; set; }
        [DataMember]
        public string PROCESS_CODE { get; set; }
        [DataMember]
        public string DEFECT_NO { get; set; }
        public PendingSpecInspectionDetails()
        {
            specId = 0;
            isClosed = 0;
            reasonId = 0;
            declarationType = (int)Enumerators.VehicleInspection.DeclarationType.PendingSpecInspection;
            defectDescription = string.Empty;
            PROCESS_ID = 0;
            PROCESS_CODE = string.Empty;
            DEFECT_NO = string.Empty;
        }
    }
    [DataContract]
    public class PendingProcessInspectionDetails
    {
        [DataMember]
        public int areaId { get; set; }
        [DataMember]
        public int reasonId { get; set; }
        [DataMember]
        public int declarationType { get; set; }
        [DataMember]
        public int isClosed { get; set; }
        public PendingProcessInspectionDetails()
        {
            areaId = 0;
            reasonId = 0;
            declarationType = (int)Enumerators.VehicleInspection.DeclarationType.PendingAreaInspection;
            isClosed = (int)Enumerators.VehicleInspection.DefectStatus.NotClosed;
        }
    }
    [DataContract]
    public class SubAssyMarriageDefectDetails
    {
        [DataMember]
        public int subAssyPartID { get; set; }
        [DataMember]
        public string defectDescription { get; set; }
        [DataMember]
        public int declarationType { get; set; }
        [DataMember]
        public int isClosed { get; set; }

        [DataMember]
        public string SUB_ASSY_PART_NUM { get; set; }
        [DataMember]
        public decimal PK_ID_LINE { get; set; }
        public SubAssyMarriageDefectDetails()
        {
            subAssyPartID = 0;
            isClosed = 0;
            declarationType = (int)Enumerators.VehicleInspection.DeclarationType.SubAssyMarriageDefect;
            defectDescription = string.Empty;
            SUB_ASSY_PART_NUM = string.Empty;
            PK_ID_LINE = 0;
        }
    }
    [DataContract]
    public class SubAssyMarriagePendingDetails
    {
        [DataMember]
        public int subAssyPartID { get; set; }

        [DataMember]
        public int declarationType { get; set; }
        [DataMember]
        public int isClosed { get; set; }
        [DataMember]
        public int reasonId { get; set; }


        public SubAssyMarriagePendingDetails()
        {
            subAssyPartID = 0;
            isClosed = 0;
            declarationType = (int)Enumerators.VehicleInspection.DeclarationType.SubAssyMarriagePending;
            reasonId = 0;
        }
    }
}
