using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenAffectedDetails
{
    public class GetHenkatenAffectedItemsIP : InputDto
    {
        [DataMember]
        public string PK_ID_VEHICLE { get; set; }
    }
}
