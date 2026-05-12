using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.Interface.DefectDetails
{
    [DataContract]
    public class PostAddedDefectDetailsIP : InputDto
    {
        [DataMember]
        public string vehicleVIN { get; set; }
        [DataMember]
        public string lineCode { get; set; }
        [DataMember]
        public int shiftId { get; set; }
        
        [DataMember]
        public int scanHistoryId { get; set; }
        [DataMember]
        public string applicationPath { get; set; }
        [DataMember]
        public string defectImagePath { get; set; }
        [DataMember]
        public int defectSource { get; set; }
        [DataMember]
        public List<DefectInfo> defects { get; set; }
        [DataMember]
        public string DefectshopCode { get; set; }
        [DataMember]
        public int DivisionId { get; set; }
        [DataMember]
        public string sub_Assy_Part_No { get; set; }
        [DataMember]
        public bool isSubAssy { get; set; } 
        [DataMember]
        public bool is_Inline_Repair { get; set; }
        [DataMember]
        public List<string> deviceToken { get; set; }
        [DataMember]
        public bool IsInlinerepair { get; set; } 
        [DataMember]
        public decimal QIdivisionId { get; set; }
        public PostAddedDefectDetailsIP()
        {
            vehicleVIN = string.Empty;
            lineCode = string.Empty;
            userId = string.Empty;
            processCode = string.Empty;
            shiftId = 0;
            defectSource = (int)Enumerators.VehicleInspection.DefectSource.WebDeclared;
            defects = new List<DefectInfo>();
            DefectshopCode = string.Empty;
            DivisionId = 0;
            sub_Assy_Part_No = string.Empty;
            isSubAssy = false;
            is_Inline_Repair=false;
            deviceToken = new List<string>();
            IsInlinerepair = false;
            QIdivisionId = 0;
        }
    }
    [DataContract]
    public class DefectInfo
    {
        [DataMember]
        public int declarationType { get; set; }
        [DataMember]
        public int shopId { get; set; }
        [DataMember]
        public int categoryId { get; set; }
        [DataMember]
        public int lineId { get; set; }
        [DataMember]
        public int processId { get; set; }
       
        [DataMember]
        public int areaId { get; set; }
        [DataMember]
        public int rankId { get; set; }
        [DataMember]
        public string defectDescription { get; set; }
        [DataMember]
        public byte[] defectImageInByte { get; set; }
        [DataMember]
        public string filePath { get; set; }
        [DataMember]
        public int isClosed { get; set; }
        [DataMember]
        public decimal prevDefectId { get; set; }
        [DataMember]
        public string prevDefectFilePath { get; set; }
        [DataMember]
        public decimal PK_ID_SUB_ASSY_PART { get; set; }
        public DefectInfo()
        {
            declarationType = 0;
            shopId = 0;
            categoryId = 0;
            areaId = 0;
            rankId = 0;
            lineId = 0;
            processId = 0;
            defectDescription = string.Empty;
            isClosed = (int)Enumerators.VehicleInspection.DefectStatus.NotClosed;
            defectImageInByte = null;
            prevDefectId = 0;
            prevDefectFilePath = string.Empty;
            PK_ID_SUB_ASSY_PART = 0;
        }
    }
}
