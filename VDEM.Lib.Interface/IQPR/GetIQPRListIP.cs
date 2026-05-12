using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRListIP : InputDto
    {
        [DataMember]
        public string iqprId { get; set; }

        [DataMember]
        public string shift { get; set; }

        [DataMember]
        public string fromDate { get; set; }

        [DataMember]
        public string toDate { get; set; }

        [DataMember]
        public List<string> suffix { get; set; }
        [DataMember]
        public string model { get; set; }

        [DataMember]
        public string color { get; set; }

        [DataMember]
        public string categoryName { get; set; }

        [DataMember]
        public string priority { get; set; }

        [DataMember]
        public string rankName { get; set; }

        [DataMember]
        public string resp { get; set; }

        [DataMember]
        public string lineCode { get; set; }

        [DataMember]
        public string iqprStatus { get; set; }

        [DataMember]
        public string description { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public bool isConnected { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public string StartTime { get; set; }
        [DataMember]
        public string EndTime { get; set; }

        public GetIQPRListIP()
        {
            iqprId = string.Empty;
            shift = string.Empty;
            fromDate = string.Empty;
            toDate = string.Empty;
            suffix = new List<string>();
            model = string.Empty;
            color = string.Empty;
            categoryName = string.Empty;
            priority = string.Empty;
            rankName = string.Empty;
            resp = string.Empty;
            lineCode = string.Empty;
            iqprStatus = string.Empty;
            description = string.Empty;
            applicationPath = string.Empty;
            isConnected = false;
            lineMaster = new List<TB_M_LINE_MASTER>();
            StartTime = string.Empty;
            EndTime = string.Empty;
        }
    }
}
