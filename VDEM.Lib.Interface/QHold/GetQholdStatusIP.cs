using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQholdStatusIP : InputDto
    {
        [DataMember]
        public string VIN { get; set; }

        public GetQholdStatusIP()
        {
            VIN = string.Empty;
        }
    }
}
