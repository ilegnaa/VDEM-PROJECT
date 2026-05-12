using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ScheduleMap
{
    [DataContract]
    public class PutScheduleMapEditIP : InputDto
    {
        [DataMember]
        public TB_M_SCHEDULE schedulemappingData { get; set; }
        [DataMember]
        public List<string> pkIds { get; set; }
        [DataMember]
        public string UserId { get; set; }

        [DataMember]
        public string VehicleVin { get; set; }
        [DataMember]
        public string SubAssemblyPart { get; set; }

        public PutScheduleMapEditIP()
        {
            schedulemappingData = new TB_M_SCHEDULE();
            pkIds = new List<string>();
            UserId = string.Empty;
            VehicleVin = string.Empty;
            SubAssemblyPart = string.Empty;

        }
}
}
