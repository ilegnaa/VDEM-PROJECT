using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleSummary
{
    [DataContract]
    public class GetVehiclePendingSummaryOP : OutputDto
    {

        [DataMember]
        public List<TB_M_PROCESS_SUMMARY> tB_M_PROCESS_SUMMARY { get; set; }
        [DataMember]
        public int VehiclesCount { get; set; }
        [DataMember]
        public int SubpartCount { get; set; }
        [DataMember]
        public int ProcessCount { get; set; }
        


        public GetVehiclePendingSummaryOP()
        {
            VehiclesCount = 0;
            ProcessCount = 0;
            SubpartCount = 0;


        }
    }
}
