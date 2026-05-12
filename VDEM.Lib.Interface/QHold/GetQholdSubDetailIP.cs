using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQholdSubDetailIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        public GetQholdSubDetailIP()
        {
            pkId = string.Empty;
        }

    }
}
