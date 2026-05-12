using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.Report
{
    [DataContract]
    public class GetReportToRenderIP : InputDto
    {
        [DataMember]
        public string url { get; set; }
        [DataMember]
        public string fileName { get; set; }
        public GetReportToRenderIP()
        {
            url = string.Empty;
            fileName = string.Empty;
        }
    }
}
