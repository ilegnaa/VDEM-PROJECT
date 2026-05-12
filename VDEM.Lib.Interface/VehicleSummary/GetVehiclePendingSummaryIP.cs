using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleSummary
{
    [DataContract]
    public class GetVehiclePendingSummaryIP : InputDto
    {
        [DataMember]
        public int lineID { get; set; }
        [DataMember]
        public int processID { get; set; }
        [DataMember]
        public int groupID { get; set; }
        [DataMember]
        public bool isSubAssy { get; set; }





        public GetVehiclePendingSummaryIP()
        {
           
            lineID = 0;
            groupID = 0;
            processID = 0;
            isSubAssy = false;


        }
    }


}
