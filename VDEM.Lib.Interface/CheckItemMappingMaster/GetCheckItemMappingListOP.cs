using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.CheckItemMappingMaster
{
    [DataContract]
    public class GetCheckItemMappingListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_CHECK_ITEM_SFX_PR_MAP> checkItemMapMaster { get; set; }

        [DataMember]
        public int RowCount { get; set; }
        [DataMember]
        public List<ScheduleMappingData> scheduleMappingData { get; set; }
        [DataMember]
        public bool IsActivityStarted { get; set; }

        [DataMember]
        public string SCHEDULE_CODE { get; set; }
        public GetCheckItemMappingListOP()
        {
            checkItemMapMaster = new List<TB_M_CHECK_ITEM_SFX_PR_MAP>();
            RowCount = 0;
            scheduleMappingData = new List<ScheduleMappingData>();
            IsActivityStarted = false;
            SCHEDULE_CODE = string.Empty;
        }

        public class ScheduleMappingData
        {
           public decimal PK_ID { get; set; }
           public decimal PK_ID_PLANT { get; set; }
           public decimal PK_ID_DIVISION { get; set; }
           public decimal PK_ID_MODEL { get; set; }
           public decimal PK_ID_PROCESS { get; set; }
           public string SCHEDULE_ID { get; set; }
           public DateTime? SCHEDULE_IMPLIMENT_DATE { get; set; }
           public TimeSpan? SCHEDULE_IMPLIMENT_TIME { get; set; }
           public decimal PK_ID_VEHICLE { get; set; }
           public decimal PK_ID_SUBASSY { get; set; }
           public DateTime? MOBILE_SYNCH_DATETIME { get; set; }
            public ScheduleMappingData()
            {
                PK_ID = 0;
                PK_ID_PLANT = 0;    
                PK_ID_DIVISION = 0;
                PK_ID_MODEL = 0;
                PK_ID_PROCESS = 0;
                SCHEDULE_ID = string.Empty;
                SCHEDULE_IMPLIMENT_DATE = DateTime.MinValue;
                SCHEDULE_IMPLIMENT_TIME = TimeSpan.Parse("00:00:00");
                PK_ID_VEHICLE = 0;
                PK_ID_SUBASSY = 0;
                MOBILE_SYNCH_DATETIME = DateTime.MinValue;
            }
        }
    }
}
