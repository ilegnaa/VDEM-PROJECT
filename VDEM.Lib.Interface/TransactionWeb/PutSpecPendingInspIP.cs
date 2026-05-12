using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleInspection;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutSpecPendingInspIP : InputDto
    {
        [DataMember]
        public decimal vehdefPkId { get; set; }
        [DataMember]
        public decimal processId { get; set; }
        [DataMember]
        public string actualValue { get; set; }
        [DataMember]
        public decimal resShopID { get; set; }
        [DataMember]
        public string reInspDecision { get; set; }
        [DataMember]
        public string createdby { get; set; }
        [DataMember]
        public bool isDefect { get; set; }
        [DataMember]
        public string vehicleVIN { get; set; }
        [DataMember]
        public int shiftId { get; set; }
        [DataMember]
        public string lineCode { get; set; }
        [DataMember]
        public string linePkid { get; set; }
        [DataMember]
        public List<SpecificationDetails> specInspectionDetails { get; set; }
        [DataMember]
        public List<SpecificationDetails> specFamilyInspectionDetails { get; set; }
        [DataMember]
        public List<CheckItemDetails> areaInspectionDetails { get; set; }

        [DataMember]
        public string Remarks { get; set; }

        [DataMember]
        public bool isProcessDefect { get; set; }

        [DataMember]
        public decimal vehiclePKID { get; set; }

        [DataMember]
        public string orgLineCd { get; set; }

        [DataMember]
        public decimal orgLine { get; set; }

        [DataMember]
        public decimal divisionid { get;set; }

        [DataMember]
        public decimal QIdivisionId { get; set; }

        [DataMember]
        public List<SubAssyMarriageDefectDetails> subAssyMarriageDefects { get; set; }
        [DataMember]
        public List<SubAssyMarriagePendingDetails> subAssyMarriagePendingDefects { get; set; }


        public PutSpecPendingInspIP()
        {
            vehdefPkId = 0;
            processId = 0;
            actualValue = string.Empty;
            resShopID = 0;
            shiftId = 0;
            reInspDecision = string.Empty;
            createdby = string.Empty;
            isDefect = false;
            vehicleVIN = string.Empty;
            lineCode = string.Empty;
            linePkid = string.Empty;
            specInspectionDetails = new List<SpecificationDetails>();
            areaInspectionDetails = new List<CheckItemDetails>();
            Remarks = string.Empty;
            isProcessDefect = false;
            vehiclePKID = 0;
            orgLine = 0;
            orgLineCd = string.Empty;
            specFamilyInspectionDetails = new List<SpecificationDetails>();
            divisionid = 0;
            QIdivisionId=0;
            subAssyMarriageDefects = new List<SubAssyMarriageDefectDetails>();
            subAssyMarriagePendingDefects= new List<SubAssyMarriagePendingDetails>();
        }
    }
}
