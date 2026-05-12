using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.MasterData
{
    [DataContract]
    public class GetMasterDataIP : InputDto
    {
        [DataMember]
        public int masterDataCount { get; set; }
        [DataMember]
        public int mappedDataCount { get; set; }
        [DataMember]
        public string plantCode { get; set; }
        [DataMember]
        public int pk_id_Division { get; set; }
        [DataMember]
        public int lastSchedulePkId { get; set; }
        [DataMember]
        public bool isMasterRecordSync { get; set; }
        [DataMember]
        public List<ScheduleResult> scheduleList { get; set; }



        public GetMasterDataIP()
        {
            userId = string.Empty;
            source = string.Empty;
            masterDataCount = 0;
            plantCode = string.Empty;
            deviceId = string.Empty;
            pk_id_Division = 0;
            lastSchedulePkId = 0;
            isMasterRecordSync = false;
            scheduleList = new List<ScheduleResult>();

          
        }
    }
    [DataContract]
    public class ScheduleResult
    {
        [DataMember]
        public decimal SCHEDULE_PK_ID { get; set; }
        [DataMember]
        public decimal LastSyncedPK_ID { get; set; }
        public ScheduleResult()
        {
            SCHEDULE_PK_ID = 0;
            LastSyncedPK_ID = 0;
           

        }

    }
}
