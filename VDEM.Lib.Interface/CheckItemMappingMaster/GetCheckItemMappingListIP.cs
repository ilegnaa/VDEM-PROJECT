using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemMappingListIP : InputDto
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
        public string colorCode { get; set; }

        [DataMember]
        public string manualCode { get; set; }

        [DataMember]
        public string areaMainPkId { get; set; }

        [DataMember]
        public string areaPkId { get; set; }

        [DataMember]
        public string CheckItemPkId { get; set; }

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

        public GetCheckItemMappingListIP()
        {
            plantPKId = string.Empty;
            divisionPKId = string.Empty;
            processPKId = string.Empty;
            katashikiPkId = string.Empty;
            suffixPkId = string.Empty;
            colorCode = string.Empty;
            manualCode = string.Empty;
            areaMainPkId = string.Empty;
            areaPkId = string.Empty;
            CheckItemPkId = string.Empty;
            isActive = string.Empty;
            modelPKId = string.Empty;
            linePkId = string.Empty;
            plantName= string.Empty;
            division = string.Empty;
            pageSize = 0;
            pageIndex = 0;
            PK_ID_SCHEDULE = 0;
            isFromSchedule = false;
            ACTIVE_STATUS = string.Empty;
            IsModified = false;
            ModifiedBy = string.Empty;
            ModifyDes=string.Empty;
            IsSameSchedule = false;
        }
    }
}
