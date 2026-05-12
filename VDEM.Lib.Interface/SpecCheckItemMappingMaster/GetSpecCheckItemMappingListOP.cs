using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using static VDEM.Lib.Interface.CheckItemMappingMaster.GetCheckItemMappingListOP;

namespace VDEM.Lib.Interface.SpecCheckItemMappingMaster
{
    [DataContract]
    public class GetSpecCheckItemMappingListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MAPPING> specCheckItemMapMaster { get; set; }

        [DataMember]
        public int RowCount { get; set; }
        [DataMember]
        public List<ScheduleMappingData> scheduleMappingData { get; set; }
        [DataMember]
        public bool IsActivityStarted { get; set; }
        [DataMember]
        public string SCHEDULE_CODE { get; set; }

        public GetSpecCheckItemMappingListOP()
        {
            specCheckItemMapMaster = new List<TB_M_SPEC_CHECKLIST_MAPPING>();
            RowCount = 0;
            scheduleMappingData = new List<ScheduleMappingData>();
            IsActivityStarted = false;
            SCHEDULE_CODE = string.Empty;
        }
    }
}
