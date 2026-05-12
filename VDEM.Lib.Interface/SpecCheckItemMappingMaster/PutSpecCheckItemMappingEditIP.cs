using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.CheckItemMappingMaster;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class PutSpecCheckItemMappingEditIP : InputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MAPPING> SpecCheckItemMapMaster { get; set; }

        [DataMember]
        public List<DelObject> delValues { get; set; }

        [DataMember]
        public bool isCopyData { get; set; }

        [DataMember]
        public List<MergeValObject> MergeValues { get; set; }

        [DataMember]
        public string plantName { get; set; }


        [DataMember]
        public string divisionName { get; set; }

        [DataMember]
        public string divisionPkId { get; set; }

        [DataMember]
        public decimal PK_ID_SCHEDULE { get; set; }

        [DataMember]
        public List<ModifiedItems> ModifiedPKIds { get; set; }
        [DataMember]
        public bool IsScheduleEdit { get; set; }

        [DataMember]
        public string PlantCode { get; set; }

        public PutSpecCheckItemMappingEditIP()
        {
            SpecCheckItemMapMaster = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            delValues = new List<DelObject>();
            isCopyData = false;
            plantName = string.Empty;
            divisionName = string.Empty;
            divisionPkId = string.Empty;
            PK_ID_SCHEDULE = 0;
            ModifiedPKIds = new List<ModifiedItems>();
            IsScheduleEdit = false;
            PlantCode = string.Empty;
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
        public string specitemPkid { get; set; }
        public string manualPkid { get; set; }

        public MergeValObject()
        {
            plantPkid = string.Empty;
            divisionPkid= string.Empty;
            processPkid = string.Empty;
            colorPkid = string.Empty;
            modelPkid = string.Empty;
            katashikiPkid = string.Empty;
            suffixPkid = string.Empty;
            specitemPkid = string.Empty;
            manualPkid = string.Empty;
        }
    }
}
