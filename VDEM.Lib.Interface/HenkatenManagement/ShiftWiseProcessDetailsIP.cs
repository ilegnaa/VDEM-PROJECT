using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenManagement
{
    [DataContract]
    public class ShiftWiseProcessDetailsIP : InputDto
    {
        [DataMember]
        public string shiftID { get;set; }

        public ShiftWiseProcessDetailsIP()
        {
            shiftID = string.Empty;
        }
    }
}
