using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class DeleteQholdVehicleIP : InputDto
    {
        [DataMember]
        public List<string> pkid { get; set; }

        [DataMember]
        public string shiftName { get; set; }
        [DataMember]
        public string reason { get; set; }

        public DeleteQholdVehicleIP()
        {
            pkid = new List<string>();
            shiftName = string.Empty;
            reason = string.Empty;
        }
    }
}
