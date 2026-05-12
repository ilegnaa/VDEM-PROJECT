using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Policy;
using System.Text;

namespace VDEM.Lib.Interface.HenkathenMaster
{
    public class GetHenkatenListIP:InputDto
    {
        [DataMember]
        public int plantid { get;set; }
        [DataMember]
        public int divisionid { get;set; }

        [DataMember]
        public string fromDate { get; set; }

        [DataMember]
        public string toDate { get; set; }

        [DataMember]
        public string LineName { get;set; }

        [DataMember]
        public List<string> Group { get; set; }

        [DataMember]
        public List<string> Process { get; set; }

        [DataMember]
        public string shift { get; set; }

        [DataMember]
        public string henkatencategory { get; set; }

        [DataMember]
        public string henkatenAction { get;set; }

        [DataMember]
        public string Riskstatus { get; set; }

        [DataMember]
        public string Status { get; set; }

        [DataMember]
        public string HenkathenregNo {  get; set; }

        [DataMember]
        public string StartTime { get; set; }

        [DataMember]
        public string EndTime { get; set; } 

        public GetHenkatenListIP()
        {
            plantid = 0;
            divisionid = 0;
            fromDate = string.Empty;
            toDate =string.Empty;
            LineName = string.Empty;
            Group = new List<string>();
            Process = new List<string>();
            shift = string.Empty;
            henkatencategory = string.Empty;
            henkatenAction= string.Empty;
            Riskstatus = string.Empty;
            Status = string.Empty;
            HenkathenregNo = string.Empty;
            StartTime = string.Empty;
            EndTime = string.Empty;
        }

    }
}
