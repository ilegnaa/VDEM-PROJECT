using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecCheckItemMaster
{
    [DataContract]
    public class GetSpecCheckItemListIP : InputDto
    {
        [DataMember]
        public string plantPkId { get; set; }

        [DataMember]
        public string divisionPkId { get; set; }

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
        public string plantName { get; set; }


        [DataMember]
        public bool defectdata { get; set; }

        [DataMember]
        public string division { get; set; }

        public GetSpecCheckItemListIP()
        {
            plantPkId = string.Empty;
            divisionPkId = string.Empty;    
            departmentPkId = string.Empty;
            inspectionLinePkId = string.Empty;
            modelPkId = string.Empty;
            specElementPkId = string.Empty;
            categoryPkId = string.Empty;
            rankPkId = string.Empty;
            priorityPkId = string.Empty;
            respoPkId = string.Empty;
            zonePkId = string.Empty;
            defectdata = false;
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
            plantName = string.Empty;
            division = string.Empty;
        }
    }
}
