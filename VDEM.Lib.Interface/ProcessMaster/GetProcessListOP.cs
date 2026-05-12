using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System;

namespace VDEM.Lib.Interface.ProcessMaster
{
    [DataContract]
    public class GetProcessListOP : OutputDto
    {
        [DataMember]
        public List<PROCESS_MASTER> processMaster { get; set; }

        public GetProcessListOP()
        {
            processMaster = new List<PROCESS_MASTER>();
        }
    }

    public class PROCESS_MASTER
    {
        public decimal PK_ID { get; set; }
        public decimal PK_ID_PLANT { get; set; }
        public decimal PK_ID_DIVISION { get; set; }
        public decimal PK_ID_DEPT { get; set; }
        public decimal PK_ID_LINE { get; set; }
        public string LINE_NAME { get; set; }
        public decimal PK_ID_PITCH { get; set; }
        //public decimal? PK_ID_MFG_PROCESS_CAT { get; set; }
        public string PROCESS_NAME { get; set; }
        public string PROCESS_CODE { get; set; }
        public string PROCESS_QR_CODE { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_MANDATORY { get; set; }
        public string RANK_CATEGORY { get; set; }
        public string PROCESS_CATEGORY { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public string UPDATE_BY { get; set; }
        public DateTime UPDATE_DATE { get; set; }
    }
}
