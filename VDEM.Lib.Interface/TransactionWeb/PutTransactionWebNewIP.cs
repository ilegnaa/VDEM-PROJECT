using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.VehicleInspection;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutTransactionWebNewIP : InputDto
    {
        [DataMember]
        public TB_R_VEH_DEFECT_D vehDefect { get; set; }

        [DataMember]
        public string abCondition { get; set; }

        [DataMember]
        public string defCategory { get; set; }

        [DataMember]
        public string areaMain { get; set; }

        [DataMember]
        public string areaPkId { get; set; }

        [DataMember]
        public string zone { get; set; }

        [DataMember]
        public bool isEdit { get; set; }

        [DataMember]
        public string Remarks { get; set; }

        [DataMember]
        public string abConditionPkId { get; set; }

        [DataMember]
        public string defCategoryPkId { get; set; }

        [DataMember]
        public string zonePkId { get; set; }

        [DataMember]
        public List<SpecificationDetails> specFamilyInspectionDetails { get; set; }

        [DataMember]
        public bool familyDefect { get; set; }

        [DataMember]
        public string vehicleVIN { get; set; }

        [DataMember]
        public int shiftId { get; set; }

        [DataMember]
        public string lineCode { get; set; }
        [DataMember]
        public int resplineId { get;set; }
        [DataMember]
        public int respProcessId { get; set; }

        [DataMember]
        public string SubassyPart { get; set; }
        public PutTransactionWebNewIP()
        {
            vehDefect = new TB_R_VEH_DEFECT_D();
            abCondition = string.Empty;
            defCategory = string.Empty;
            areaMain = string.Empty;
            areaPkId = string.Empty;
            zone = string.Empty;
            isEdit = false;
            Remarks = string.Empty;
            abConditionPkId = string.Empty;
            defCategoryPkId = string.Empty;
            zonePkId = string.Empty;
            specFamilyInspectionDetails = new List<SpecificationDetails>();
            familyDefect = false;
            vehicleVIN = string.Empty;
            shiftId = 0;
            lineCode = string.Empty;
            resplineId = 0;
            respProcessId = 0;
            SubassyPart = string.Empty;
        }
    }
}
