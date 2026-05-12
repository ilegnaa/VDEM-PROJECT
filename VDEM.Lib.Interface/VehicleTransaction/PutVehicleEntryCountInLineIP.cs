using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    [DataContract]
    public class PutVehicleEntryCountInLineIP : InputDto
    {
        [DataMember]
        public int lineId { get; set; }
        [DataMember]
        public string lineCode { get; set; }
        [DataMember]
        public string vinNo { get; set; }
        [DataMember]
        public int QIdivisionId { get; set; }
        [DataMember]
        public int shopdivisionId { get; set; }
        PutVehicleEntryCountInLineIP()
        {
            lineId = 0;
            vinNo = string.Empty;
            lineCode = string.Empty;
            QIdivisionId = 0;
            shopdivisionId = 0;
        }
    }
}
