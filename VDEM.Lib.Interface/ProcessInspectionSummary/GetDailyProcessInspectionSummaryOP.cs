using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessInspectionSummary
{
    [DataContract]
    public class GetDailyProcessInspectionSummaryOP : OutputDto
    {
        [DataMember]
        public int totalVehicleInspected { get; set; }
        [DataMember]
        public int freshVehicles { get; set; }
        [DataMember]
        public int reInspectionVehicles { get; set; }
        [DataMember]
        public int pendingVehicles { get; set; }
        [DataMember]
        public int totalDefectsIdentified { get; set; }
        [DataMember]
        public int defectAdded { get; set; }
        [DataMember]
        public int declarationAdded { get; set; }
        [DataMember]
        public int ItemsChecked { get; set; }
        [DataMember]
        public int specItems { get; set; }
        public GetDailyProcessInspectionSummaryOP()
        {
            totalVehicleInspected = 0;
            freshVehicles = 0;
            reInspectionVehicles = 0;
            pendingVehicles = 0;
            totalDefectsIdentified = 0;
            defectAdded = 0;
            declarationAdded = 0;
            ItemsChecked = 0;
            specItems = 0;
        }

    }
}
