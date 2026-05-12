using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    [DataContract]
    public class PostVehicleApplicableIdDetailsIP :InputDto
    {
        [DataMember]
        public int process_Id { get; set; }
        [DataMember]
        public bool isSubAssy { get; set; }
        [DataMember]
        public string vin { get; set; }
        [DataMember]
        public string sub_Assy_Part_No { get; set; }
        [DataMember]
        public int SyncDataExpiryDays { get; set; }
    }
}
