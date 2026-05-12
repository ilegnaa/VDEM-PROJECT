using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemViewHistoryOP:OutputDto
    {
        [DataMember]
        public List<TB_M_CHECK_ITEM_SFX_PR_MAP> CheckItemhistory { get; set; }

        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MAPPING> SpecItemhistory { get; set; }

        [DataMember]
        public List<ScheduleIDs> tmpschedule { get; set; }  

        public GetCheckItemViewHistoryOP()
        {
            CheckItemhistory= new List<TB_M_CHECK_ITEM_SFX_PR_MAP> ();
            SpecItemhistory = new List<TB_M_SPEC_CHECKLIST_MAPPING> ();
            tmpschedule = new List<ScheduleIDs>();
        }

        public class ScheduleIDs
        {
            public decimal PK_ID { get; set; }
            public string SCHEDULE_ID { get; set; }

            public ScheduleIDs()
            {
                PK_ID = 0;
                SCHEDULE_ID = string.Empty;
            }
        }
    }
}
