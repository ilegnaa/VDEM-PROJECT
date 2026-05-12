using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetSpecConditionItemsListOP : OutputDto
    {
        [DataMember]
        public List<SpecConditions> specCondition { get; set; }

        [DataMember]
        public TB_M_SCHEDULE applicableSchedule { get; set; }
        

        public GetSpecConditionItemsListOP()
        {
            specCondition = new List<SpecConditions>();
            applicableSchedule = new TB_M_SCHEDULE();
        }

    }

    public class SpecConditions
    {
        public decimal pkId { get; set; }

        public decimal pkId_Spec { get; set; }

        public decimal specItemMapkId { get; set; }

        public string specConditionName { get; set; }

        public string specConditionPhoto { get; set; }

        public decimal specConStdId { get; set; }

        public bool isGalc { get; set; }

        public string galcCondition { get; set; }

        public string stdCondition { get; set; }

        public bool isGalcMultiple { get; set; }

        public bool isPartScan { get; set; }

        public string fromToValue { get; set; }

        public string fromToValue1 { get; set; }

        public string fromToValue2 { get; set; }

        public string selectCondition1 { get; set; }

        public string selectCondition2 { get; set; }

        public SpecConditions()
        {
            specConditionName = string.Empty;
            specConditionPhoto = string.Empty;
            pkId = 0;
            pkId_Spec = 0;
            specItemMapkId = 0;
            specConStdId = 0;
            isGalc = false;
            galcCondition = string.Empty;
            stdCondition = string.Empty;
            fromToValue = string.Empty;
            fromToValue1 = string.Empty;
            fromToValue2 = string.Empty;
            isGalcMultiple = false;
            isPartScan = false;
            selectCondition1 = string.Empty;
            selectCondition2 = string.Empty;
        }
    }


}
