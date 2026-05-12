using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQHoldVinIP : InputDto
    {
       [DataMember]
       public string qholdNo { get; set; }

        [DataMember]
        public string vinNo { get; set; }
        public GetQHoldVinIP()
        {
            qholdNo = string.Empty;
            vinNo = string.Empty;
        }
    }
}
