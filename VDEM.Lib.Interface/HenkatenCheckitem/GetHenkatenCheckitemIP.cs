using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenCheckitem
{
    public class GetHenkatenCheckitemIP :InputDto
    {
        [DataMember]
        public bool isSubAssy { get; set; }

        [DataMember]
        public int processID { get; set; }
        [DataMember]
        public string vehicleVIN { get; set; }
    }
}
