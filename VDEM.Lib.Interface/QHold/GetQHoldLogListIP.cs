using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQHoldLogListIP : InputDto
    {
        [DataMember]
        public string plant { get; set; }

        [DataMember]
        public string model { get; set; }

        [DataMember]
        public string fromDate { get; set; }

        [DataMember]
        public string toDate { get; set; }

        [DataMember]
        public string brand { get; set; }

        [DataMember]
        public string engine { get; set; }

        [DataMember]
        public List<string> suffix { get; set; }

        [DataMember]
        public string color { get; set; }

        [DataMember]
        public string shift { get; set; }

        [DataMember]
        public string areaMain { get; set; }

        [DataMember]
        public string zone { get; set; }

        [DataMember]
        public string categoryName { get; set; }

        [DataMember]
        public string rankName { get; set; }

        [DataMember]
        public string resp { get; set; }

        [DataMember]
        public string lineCode { get; set; }

        [DataMember]
        public string priority { get; set; }

        [DataMember]
        public string qholdStatus { get; set; }

        [DataMember]
        public string description { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        public GetQHoldLogListIP()
        {
            plant = string.Empty;
            model = string.Empty;
            fromDate = string.Empty;
            toDate = string.Empty;
            brand = string.Empty;
            engine = string.Empty;
            suffix = new List<string>();
            color = string.Empty;
            shift = string.Empty;
            areaMain = string.Empty;
            zone = string.Empty;
            categoryName = string.Empty;
            rankName = string.Empty;
            resp = string.Empty;
            lineCode = string.Empty;
            priority = string.Empty;
            qholdStatus = string.Empty;
            description = string.Empty;
            lineMaster = new List<TB_M_LINE_MASTER>();
        }
    }
}
