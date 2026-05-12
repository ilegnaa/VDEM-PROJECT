using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ExportInspCheckItemMaster
{
    [DataContract]
    public class GetexportInspCheckItemListIP : InputDto
    {
        [DataMember]
        public string departmentPkId { get; set; }

        [DataMember]
        public string inspectionLinePkId { get; set; }

        [DataMember]
        public string modelPkId { get; set; }

        [DataMember]
        public string vehicleAreaPkId { get; set; }

        [DataMember]
        public string areaMainPkId { get; set; }

        [DataMember]
        public string categoryPkId { get; set; }

        [DataMember]
        public string rankPkId { get; set; }

        [DataMember]
        public string priorityPkId { get; set; }

        [DataMember]
        public string respoPkId { get; set; }

        [DataMember]
        public string zonePkId { get; set; }

        [DataMember]
        public string systemPkId { get; set; }

        [DataMember]
        public string fucntionPkId { get; set; }

        [DataMember]
        public string inspMethPkId { get; set; }

        [DataMember]
        public string renInspPkId { get; set; }

        [DataMember]
        public string mfgCatPkId { get; set; }

        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public int pageSize { get; set; }

        [DataMember]
        public int pageIndex { get; set; }

        [DataMember]
        public bool allData { get; set; }

        [DataMember]
        public string CheckItemPkId { get; set; }

        [DataMember]
        public string ImagePath { get; set; }

        [DataMember]
        public string ImagesZipto { get; set; }

        [DataMember]
        public string ImagePathPrefix { get; set; }
        [DataMember]
        public string divisionPkId { get; set; }

        public GetexportInspCheckItemListIP()
        {
            departmentPkId = string.Empty;
            inspectionLinePkId = string.Empty;
            modelPkId = string.Empty;
            vehicleAreaPkId = string.Empty;
            areaMainPkId = string.Empty;
            categoryPkId = string.Empty;
            rankPkId = string.Empty;
            priorityPkId = string.Empty;
            respoPkId = string.Empty;
            zonePkId = string.Empty;
            systemPkId = string.Empty;
            fucntionPkId = string.Empty;
            inspMethPkId = string.Empty;
            isActive = string.Empty;
            pageSize = 0;
            pageIndex = 0;
            allData = false;
            CheckItemPkId = string.Empty;
            ImagePath = string.Empty;
            ImagesZipto = string.Empty;
            ImagePathPrefix = string.Empty;
            divisionPkId = string.Empty;
        }
    }
}
