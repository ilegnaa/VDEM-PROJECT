using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.Report
{
    [DataContract]
    public class GetNotifierFileOfSavedOP : OutputDto
    {
        [DataMember]
        public int notifier { get; set; }
        [DataMember]
        public string filePath { get; set; }
        public GetNotifierFileOfSavedOP()
        {
            notifier = 0;
            filePath = string.Empty;
        }
    }
}
