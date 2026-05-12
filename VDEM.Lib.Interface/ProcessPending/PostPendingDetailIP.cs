using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.ProcessPending
{
    public class PostPendingDetailIP : InputDto
    {

        [DataMember]
        public bool isSubAssy { get; set; }

        [DataMember]
        public int processID { get; set; }
        [DataMember]
        public string vehicleVIN { get; set; }
        [DataMember]
        public List<string> deviceToken { get; set; }
        [DataMember]
        public string  VIN { get; set; }
        [DataMember]
        public string Process_Name { get; set; }

    }

}
