using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckMappingSheetOP : OutputDto
    {
        [DataMember]
        public List<CheckItem> checkItemMappings { get; set; }
        public GetCheckMappingSheetOP()
        {
            checkItemMappings = new List<CheckItem>();
        }
    }

    public class CheckItem
    {
        public string plantName { get; set; }
        public string divisionName { get; set; }
        public string departmentName { get; set; }
        public string inspLine { get; set; }
        public string processName { get; set; }
        public string modelName { get; set; }
        public string katashikiCode { get; set; }
        public string suffixCode { get; set; }
        public string colorCode { get; set; }
        public string cvisNo { get; set; }
        public string vehAreaMain { get; set; }
        public string vehAreaElement { get; set; }
        public string inspCheckItem { get; set; }
        public string inspFrequency { get; set; }
        public string checkItemPriority { get; set; }
        public string vehZone { get; set; }
        public string vehSystem { get; set; }
        public string vehFunction { get; set; }
        public string reInspLocation { get; set; }
        public string mfgLine { get; set; }
        public string mfgProcess { get; set; }
        public string mfgCategory { get; set; }
        public string TEBA { get; set; }
        public string jkk { get; set; }
        public string wisNo { get; set; }
        public bool isActive { get; set; }
        public string CheckItemGroup { get; set; }
        public string AbnormalCondition { get; set; }
        public string MinToleranceValue { get; set; }
        public string MaxToleranceValue { get; set; }
        public string MeasurementUnits { get; set; }
        public string DefectRank { get; set; }
        public string DefectResponsibility { get; set; }
        public string InspectionMethod { get; set; }
        public string DefectCategory { get; set; }
        public string DisplaySequence { get; set; }

        

        public CheckItem()
        {
            plantName = string.Empty;
            divisionName = string.Empty;
            departmentName = string.Empty;
            inspLine = string.Empty;
            cvisNo = string.Empty;
            modelName = string.Empty;
            vehAreaMain = string.Empty;
            vehAreaElement = string.Empty;
            inspCheckItem = string.Empty;
            inspFrequency = string.Empty;
            checkItemPriority = string.Empty;
            vehZone = string.Empty;
            vehSystem = string.Empty;
            vehFunction = string.Empty;
            reInspLocation = string.Empty;
            mfgLine = string.Empty;
            mfgProcess = string.Empty;
            mfgCategory = string.Empty;
            TEBA = string.Empty;
            jkk = string.Empty;
            wisNo = string.Empty;
            suffixCode = string.Empty;
            katashikiCode = string.Empty;
            colorCode = string.Empty;
            processName = string.Empty;
        }
    }
}
