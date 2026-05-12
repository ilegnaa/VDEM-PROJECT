using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionWebListIP : InputDto
    {
        [DataMember]
        public string linePkId { get; set; }

        [DataMember]
        public string rankName { get; set; }

        [DataMember]
        public string respName { get; set; }

        [DataMember]
        public string catName { get; set; }

        [DataMember]
        public string DefLineReg { get; set; }

        [DataMember]
        public string vehiclePkId { get; set; }

        [DataMember]
        public string vehicleEntry { get; set; }

        [DataMember]
        public string declareType { get; set; }

        [DataMember]
        public string decisionType { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public bool isSearchList { get; set; }

        [DataMember]
        public bool isVehicleR0 { get; set; }

        [DataMember]
        public string lineIdCheck { get; set; }

        [DataMember]
        public string manSfxCode { get; set; }
        [DataMember]
        public int PPOInspection { get; set; }
        [DataMember]
        public int FinalInspection { get; set; }
        [DataMember]
        public string VIN { get; set; }
        [DataMember]
        public int LineID { get; set; }
        [DataMember]
        public int DivisionId {  get; set; }
        [DataMember]
        public bool IS_VEHICLE_IN_QI { get;set; }
        [DataMember]
        public bool isQIshopclicked { get; set; }

        public GetTransactionWebListIP()
        {
            linePkId = string.Empty;
            rankName = string.Empty;
            respName = string.Empty;
            catName = string.Empty;
            DefLineReg = string.Empty;
            vehiclePkId = string.Empty;
            vehicleEntry = string.Empty;
            declareType = string.Empty;
            decisionType = string.Empty;
            applicationPath = string.Empty;
            isSearchList = false;
            isVehicleR0 = false;
            lineIdCheck = string.Empty;
            manSfxCode = string.Empty;
            PPOInspection = 0;
            VIN = string.Empty;
            LineID = 0;
            DivisionId = 0;
            IS_VEHICLE_IN_QI = false;
            isQIshopclicked = false;
        }
    }
}
