using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemCommunicationMappingListForDownloadOP : OutputDto
    {
        [DataMember]
        public List<specItemCommunicationMap> specCheckItemCommunicationMapMaster { get; set; }

        [DataMember]
        public string filePath { get; set; }


        public GetSpecCheckItemCommunicationMappingListForDownloadOP()
        {
            specCheckItemCommunicationMapMaster = new List<specItemCommunicationMap>();
            filePath = string.Empty;
        }
    }

    public class specItemCommunicationMap
    {
        public string PlantName { get; set; }
        public string DivisionName { get; set; }
        public string DepartmentName { get; set; }
        public string InspLine { get; set; }
        public string ModelName { get; set; }
        public string VehAreaMain { get; set; }
        public string VehSpecElement { get; set; }
        public string SpecCheckItem { get; set; }
        public string DefectRank { get; set; }
        public string DefectResponsibility { get; set; }
        public string SpecCondition { get; set; }
        public string SpecAbnormalCondition { get; set; }
        public string VHMS { get; set; }
        public string Feedback_PlantName { get; set; }
        public string Feedback_DivisionName { get; set; }
        public string Feedback_DepartmentName { get; set; }
        public string Feedback_Line { get; set; }
        public string Feedback_ProcessName { get; set; }
        public string Feedback_ProcessCategory { get; set; }
        public string Problem_Source_YES { get; set; }
        public string Shop_QG_YES { get; set; }

        public specItemCommunicationMap()
        {
            PlantName = string.Empty;
            DivisionName = string.Empty;
            DepartmentName = string.Empty;
            InspLine = string.Empty;
            ModelName = string.Empty;
            VehAreaMain = string.Empty;
            VehSpecElement = string.Empty;
            SpecCheckItem = string.Empty;
            DefectRank = string.Empty;
            DefectResponsibility = string.Empty;
            SpecCondition = string.Empty;
            SpecAbnormalCondition = string.Empty;
            VHMS = string.Empty;
            Feedback_PlantName = string.Empty;
            Feedback_DivisionName = string.Empty;
            Feedback_DepartmentName = string.Empty;
            Feedback_Line = string.Empty;
            Feedback_ProcessName = string.Empty;
            Feedback_ProcessCategory = string.Empty;
            Problem_Source_YES = string.Empty;
            Shop_QG_YES = string.Empty;
        }
    }

}
