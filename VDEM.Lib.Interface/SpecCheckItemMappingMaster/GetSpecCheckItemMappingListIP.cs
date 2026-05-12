using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemMappingListIP : InputDto
    {
        [DataMember]
        public string plantPKId { get; set; }
        [DataMember]
        public string divisionPKId { get; set; }
        [DataMember]
        public string processPKId { get; set; }


        [DataMember]
        public string modelPKId { get; set; }

        [DataMember]
        public string katashikiPkId { get; set; }

        [DataMember]
        public string suffixPkId { get; set; }

        [DataMember]
        public string manualPkId { get; set; }

        [DataMember]
        public string colorCode { get; set; }

        [DataMember]
        public string SpecItemPkId { get; set; }

        [DataMember]
        public string isActive { get; set; }

        [DataMember]
        public string linePkId { get; set; }

        [DataMember]
        public int pageSize { get; set; }

        [DataMember]
        public int pageIndex { get; set; }


        [DataMember]
        public string plantName { get; set; }


        [DataMember]
        public string division { get; set; }

        [DataMember]
        public decimal PK_ID_SCHEDULE { get; set; }

        [DataMember]
        public bool isFromSchedule { get; set; }

        [DataMember]
        public string ACTIVE_STATUS { get; set; }

        [DataMember]
        public bool IsModified { get; set; }

        [DataMember]
        public string ModifiedBy { get; set; }

        [DataMember]
        public string ModifyDes { get; set; }
        [DataMember]
        public bool IsSameSchedule { get; set; }

        public GetSpecCheckItemMappingListIP()
        {
            plantPKId = string.Empty;
            divisionPKId = string.Empty;
            processPKId = string.Empty;
            katashikiPkId = string.Empty;
            suffixPkId = string.Empty;
            manualPkId = string.Empty;
            colorCode = string.Empty;
            SpecItemPkId = string.Empty;
            isActive = string.Empty;
            modelPKId = string.Empty;
            linePkId = string.Empty;
            plantName = string.Empty;
            division = string.Empty;
            pageSize = 0;
            pageIndex = 0;
            PK_ID_SCHEDULE = 0;
            isFromSchedule = false;
            ACTIVE_STATUS = string.Empty;
            IsModified = false;
            ModifiedBy = string.Empty;
            ModifyDes = string.Empty;
            IsSameSchedule = false;
        }
    }
}
