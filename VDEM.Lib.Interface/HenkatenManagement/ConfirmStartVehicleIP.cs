using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenManagement
{
    [DataContract]
    public class ConfirmStartVehicleIP : InputDto
    {
        [DataMember]
        public string VIN { get; set; }
        [DataMember]
        public string SUB_ASSY_PARTNUMBER { get; set; }
        [DataMember]
        public int PK_ID_LINE { get; set; }
        [DataMember]
        public int PK_ID_DIVISION { get; set; }
        public ConfirmStartVehicleIP()
        {
            VIN = string.Empty;
            SUB_ASSY_PARTNUMBER  = string.Empty;
            PK_ID_LINE = 0;
            PK_ID_DIVISION = 0;

        }
    }
}
