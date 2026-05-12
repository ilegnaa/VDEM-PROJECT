using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class GetSpecMappingSheetOP : OutputDto
    {
        [DataMember]
        public List<SpecItem> specItemMappings { get; set; }
        public GetSpecMappingSheetOP()
        {
            specItemMappings = new List<SpecItem>();
        }
    }

    public class SpecItem
    {
        public string PlantName { get; set; }
        public string DivisionName { get; set; }
        public string DepartmentName { get; set; }
        public string InspLine { get; set; }
        public string InspProcess{ get; set; }
        public string ModelName { get; set; }
        public string Katashiki { get; set; }
        public string Suffix { get; set; }
        public string Color { get; set; }
        public string CvisNo { get; set; }
        public string VehAreaMain { get; set; }
        public string SpecElement { get; set; }
        public string SpecCheckItem { get; set; }
        public string InspMethod { get; set; }
        public string InspFrequency { get; set; }
        public string DefectRank { get; set; }
        public string DefectPriority { get; set; }
        public string DefectResponsibility { get; set; }
        public string VehZone { get; set; }
        public string VehSystem { get; set; }
        public string VehFunction { get; set; }
        public string ReInspLocation { get; set; }
        public string MfgLine { get; set; }
        public string MfgProcess { get; set; }
        public string MfgCategory { get; set; }
        public string TEBA { get; set; }
        public string Jkk { get; set; }
        public string WisNo { get; set; }
        public string IsGalcAvailable { get; set; }
        public string GalcScanCondition { get; set; }
        public string IsPartScanAvailable { get; set; }
        public string Standard_Condition_Part_Scan { get; set; }
        public string Selected_Value_Part_Scan { get; set; }
        public string SpecCondition { get; set; }
        public string AbnormalCondition { get; set; }
        public string DefectCategory { get; set; }
        public string DisplayOrder { get; set; }
        public string PhotoPath { get; set; }

        public SpecItem()
        {
            PlantName = string.Empty;
            DivisionName = string.Empty;    
            DepartmentName = string.Empty;
            InspLine = string.Empty;
            InspProcess = string.Empty;
            ModelName = string.Empty;
            Katashiki = string.Empty;
            Suffix = string.Empty;
            Color = string.Empty;
            CvisNo = string.Empty;
            VehAreaMain = string.Empty;
            SpecElement = string.Empty;
            SpecCheckItem = string.Empty;
            InspMethod = string.Empty;
            InspMethod = string.Empty;
            InspFrequency = string.Empty;
            DefectRank = string.Empty;
            DefectPriority = string.Empty;
            DefectResponsibility = string.Empty;
            VehZone = string.Empty;
            VehSystem = string.Empty;
            VehFunction = string.Empty;
            ReInspLocation = string.Empty;
            MfgLine = string.Empty;
            MfgProcess = string.Empty;
            MfgCategory = string.Empty;
            TEBA = string.Empty;
            Jkk = string.Empty;
            WisNo = string.Empty;
            IsGalcAvailable = string.Empty;
            GalcScanCondition = string.Empty;
            IsPartScanAvailable = string.Empty;
            Standard_Condition_Part_Scan = string.Empty;
            Selected_Value_Part_Scan = string.Empty;
            SpecCondition = string.Empty;
            AbnormalCondition = string.Empty;
            DefectCategory = string.Empty;
            DisplayOrder = string.Empty;
            PhotoPath = string.Empty;
        }
    }
}
