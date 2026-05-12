using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemCommunicationMappingMaster
{
    [DataContract]
    public class GetCheckItemCommunicationMappingListForDownloadOP : OutputDto
    {
        [DataMember]
        public List<CheckItemCommunicationMap> CheckItemCommunicationMapMaster { get; set; }

        [DataMember]
        public string filePath { get; set; }


        public GetCheckItemCommunicationMappingListForDownloadOP()
        {
            CheckItemCommunicationMapMaster = new List<CheckItemCommunicationMap>();
            filePath = string.Empty;
        }
    }

    public class CheckItemCommunicationMap
    {
        public string PlantName { get; set; }
        public string Divisioname { get; set; }
        public string DepartmentName { get; set; }
        public string InspLine { get; set; }
        public string ModelName { get; set; }
        public string VehAreaMain { get; set; }
        public string VehAreaElement { get; set; }
        public string CheckItem { get; set; }
        public string DefectResponsibility { get; set; }
        public string AbnormalCondition { get; set; }
        public string DefectRank { get; set; }
        public string VHMS { get; set; }
        public string Feedback_PlantName { get; set; }
        public string Feedback_Divisioname { get; set; }
        public string Feedback_DepartmentName { get; set; }
        public string Feedback_InspLine { get; set; }
        public string Feedback_ProcessName { get; set; }
        public string Feedback_ProcessCategory { get; set; }
        public string Problem_Source_YES { get; set; }
        public string Shop_QG_YES { get; set; }

        public CheckItemCommunicationMap()
        {
            PlantName = string.Empty;
            Divisioname = string.Empty;
            DepartmentName = string.Empty;
            InspLine = string.Empty;
            ModelName = string.Empty;
            VehAreaMain = string.Empty;
            VehAreaElement = string.Empty;
            CheckItem = string.Empty;
            DefectResponsibility = string.Empty;
            AbnormalCondition = string.Empty;
            DefectRank = string.Empty;
            VHMS = string.Empty;
            Feedback_PlantName = string.Empty;
            Feedback_Divisioname = string.Empty;
            Feedback_DepartmentName = string.Empty;
            Feedback_InspLine = string.Empty;
            Feedback_ProcessName = string.Empty;
            Feedback_ProcessCategory = string.Empty;
            Problem_Source_YES = string.Empty;
            Shop_QG_YES = string.Empty;

        }
    }
}
