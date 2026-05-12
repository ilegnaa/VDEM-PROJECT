using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleTransaction
{
    [DataContract]
    public class PostVehicleTransactionDetailsOP : OutputDto
    {
        [DataMember]
        public int vehicleEntryCount { get; set; }
        [DataMember]
        public int scanHistoryId { get; set; }
        [DataMember]
        public int APPLICABLE_ID { get; set; }
         [DataMember]
        public bool IS_MOBILE_SYNC_PENDING { get; set; }

        [DataMember]
        public bool pendingDefectsInOtherLine { get; set; }
        [DataMember]
        public TB_R_VEHICLE vehicleDetails { get; set; }

        [DataMember]
        public bool isVehicleSuffixValid { get; set; }

        [DataMember]
        public List<PendingVehicleDetails> pendingVehicleDetails { get; set; }
        [DataMember]
        public TB_R_SUBASSEMBLY subAssyDetails { get; set; }
        [DataMember]
        public bool isMarriageProcessCompleted { get; set; }
        [DataMember]
        public bool isMarriageProcess { get; set; }
        [DataMember]
        public List<int> subAssyPartId { get; set; }
        
      
        [DataMember]
        public decimal SCHEDULE_YEAR { get; set; }

        [DataMember]
        public string SCHEDULE_SEQUENCE { get; set; }
        [DataMember]
        public bool SCAN_HISTORY_ENTRY { get; set; }
        public PostVehicleTransactionDetailsOP()
        {
            vehicleEntryCount = 0;
            scanHistoryId = 0;
            pendingDefectsInOtherLine = false;
            isVehicleSuffixValid = false;
            pendingVehicleDetails = new List<PendingVehicleDetails>();
            subAssyDetails = new TB_R_SUBASSEMBLY();
            isMarriageProcessCompleted = false;
            subAssyPartId = new List<int>();        
            isMarriageProcess = false;
          
            APPLICABLE_ID = 0;
            SCAN_HISTORY_ENTRY = false;
        }
    }
    [DataContract]
    public class PendingVehicleDetails
    {
        [DataMember]
        public string VIN_NO { get; set; }
        [DataMember]
        public string BODY_NO { get; set; }
        [DataMember]
        public string ASSY_NO { get; set; }
        [DataMember]
        public double PK_ID_VEHICLE { get; set; }
        [DataMember]
        public double SUB_ASSY_VEHID { get; set; }
        public PendingVehicleDetails()
        {
            VIN_NO = string.Empty;
            BODY_NO = string.Empty;
            ASSY_NO = string.Empty;
            PK_ID_VEHICLE = 0;
            SUB_ASSY_VEHID = 0;
        }
    }
}
