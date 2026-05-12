using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionWebListPendingIP : InputDto
    {
        [DataMember]
        public string linePkId { get; set; }

        [DataMember]
        public string status { get; set; }

        [DataMember]
        public string declareType { get; set; }

        [DataMember]
        public string process { get; set; }

        [DataMember]
        public string vehiclePkId { get; set; }

        [DataMember]
        public string vehicleSuffix { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public bool isVehiclePendingR0 { get; set; }

        [DataMember]
        public int DivisionId { get; set; }

        [DataMember]
        public bool IS_VEHICLE_IN_QI { get; set; }

        [DataMember]
        public bool isQIshopclicked { get; set; }

        [DataMember]

        public int QIdivisionID { get; set; }

        public GetTransactionWebListPendingIP()
        {
            linePkId = string.Empty;
            status = string.Empty;
            declareType = string.Empty;
            process = string.Empty;
            vehiclePkId = string.Empty;
            applicationPath = string.Empty;
            isVehiclePendingR0 = false;
            vehicleSuffix = string.Empty;
            DivisionId = 0;
            IS_VEHICLE_IN_QI = false;
            isQIshopclicked = false;
            QIdivisionID = 0;
        }
    }
}
