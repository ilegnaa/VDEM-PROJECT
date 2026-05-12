using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    public class PutVehicleEntryCountInLineOP : OutputDto
    {
        [DataMember]
        public int divid { get; set; }
        [DataMember]
        public int shopid { get; set; }
        [DataMember]
        public string shopcode { get; set; }
        public PutVehicleEntryCountInLineOP()
        {
            divid = 0;
            shopid = 0;
            shopcode = string.Empty;
        }
    }
}
