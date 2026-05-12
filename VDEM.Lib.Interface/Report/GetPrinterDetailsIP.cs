using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.Report
{
    [DataContract]
    public class GetPrinterDetailsIP : InputDto
    {
        [DataMember]
        public string lineCode { get; set; }
        public GetPrinterDetailsIP()
        {
            lineCode = string.Empty;
        }
    }
}
