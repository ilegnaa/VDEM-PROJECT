using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ExportSpecCheckItemMaster
{
    [DataContract]
    public class GetExportSpecCheckItemListIP : InputDto
    {
        [DataMember]
        public string departmentPkId { get; set; }

        [DataMember]
        public string inspectionLinePkId { get; set; }

        [DataMember]
        public string modelPkId { get; set; }

        [DataMember]
        public string specElementPkId { get; set; }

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
        public string SpecItemPkId { get; set; }

        [DataMember]
        public string areaMainPkId { get; set; }

        [DataMember]
        public string ZipTo { get; set; }

        [DataMember]
        public string ToFolder { get; set; }

        [DataMember]
        public string ImagePath { get; set; }

        [DataMember]
        public string ImagePathPrefix { get; set; }

        [DataMember]
        public int pageSize { get; set; }

        [DataMember]
        public int pageIndex { get; set; }
        [DataMember]
        public string divisionPkId { get; set; }

        public GetExportSpecCheckItemListIP()
        {
            departmentPkId = string.Empty;
            inspectionLinePkId = string.Empty;
            modelPkId = string.Empty;
            specElementPkId = string.Empty;
            categoryPkId = string.Empty;
            rankPkId = string.Empty;
            priorityPkId = string.Empty;
            respoPkId = string.Empty;
            zonePkId = string.Empty;
            systemPkId = string.Empty;
            fucntionPkId = string.Empty;
            inspMethPkId = string.Empty;
            isActive = string.Empty;
            SpecItemPkId = string.Empty;
            areaMainPkId = string.Empty;
            ZipTo = string.Empty;
            ToFolder = string.Empty;
            ImagePath = string.Empty;
            ImagePathPrefix = string.Empty;
            pageSize = 0;
            pageIndex = 0;
            divisionPkId = string.Empty;
        }
    }
}
