using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class PutCheckItemMappingEditIP : InputDto
    {
        [DataMember]
        public List<TB_M_CHECK_ITEM_SFX_PR_MAP> checkItemMapMaster { get; set; }

        [DataMember]
        public List<DelObject> delValues { get; set; }

        [DataMember]
        public List<MergeValObject> MergeValues { get; set; }

        [DataMember]
        public bool isCopyData { get; set; }

        [DataMember]
        public string plantName { get; set; }

        [DataMember]
        public string divisionName { get; set; }

        [DataMember]
        public string divisionPkId { get; set; }

        [DataMember]
        public decimal PK_ID_SCHEDULE { get;set; }

        [DataMember]
        public List<ModifiedItems> ModifiedPKIds { get;set; }

        [DataMember]
        public List<TB_M_CHECK_ITEM_SFX_PR_MAP> deletedRecords { get; set; }
        [DataMember]
        public bool IsScheduleEdit { get;set; }

        [DataMember]
        public string PlantCode { get; set; }
        public PutCheckItemMappingEditIP()
        {
            checkItemMapMaster = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            delValues = new List<DelObject>();
            MergeValues = new List<MergeValObject>();
            isCopyData = false;
            plantName = string.Empty;
            divisionName= string.Empty;
            divisionPkId = string.Empty;
            PK_ID_SCHEDULE = 0;
            ModifiedPKIds= new List<ModifiedItems>();
            PlantCode = string.Empty;
            IsScheduleEdit = false;
        }
    }

    public class ModifiedItems
    {
        public decimal PK_ID { get; set; }
        public string Desc { get; set; }

        public ModifiedItems()
        {
            PK_ID = 0;
            Desc = string.Empty;
        }
    }

    public class DelObject 
    {
        public string plantPkid { get; set; }
        public string divisionPkid { get; set; }
        public string processPkid { get; set; }
        public string colorPkid { get; set; }
        public string modelPkid { get; set; }
        public string katashikiPkid { get; set; }
        public string suffixPkid { get; set; }
        public string manualPkid { get; set; }

        public DelObject()
        {
            plantPkid = string.Empty;
            divisionPkid = string.Empty;
            processPkid = string.Empty;
            colorPkid = string.Empty;
            modelPkid = string.Empty;
            katashikiPkid = string.Empty;
            suffixPkid = string.Empty;
            manualPkid = string.Empty;
        }
    }

    public class MergeValObject
    {
        public string plantPkid { get; set; }

        public string divisionPkid { get; set; }
        public string processPkid { get; set; }
        public string colorPkid { get; set; }
        public string modelPkid { get; set; }
        public string katashikiPkid { get; set; }
        public string suffixPkid { get; set; }
        public string areaPkid { get; set; }
        public string manualPkid { get; set; }
        public string checkitemPkid { get; set; }

        public MergeValObject()
        {
            plantPkid = string.Empty;
            divisionPkid = string.Empty;    
            processPkid = string.Empty;
            colorPkid = string.Empty;
            modelPkid = string.Empty;
            katashikiPkid = string.Empty;
            suffixPkid = string.Empty;
            areaPkid = string.Empty;
            manualPkid = string.Empty;
            checkitemPkid = string.Empty;
        }
    }
}
