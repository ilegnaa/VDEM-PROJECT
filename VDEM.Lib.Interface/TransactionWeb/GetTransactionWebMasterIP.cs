using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetTransactionWebMasterIP : InputDto
    {
        [DataMember]
        public string suffixcode { get; set; }

        [DataMember]
        public string colorcode { get; set; }

        [DataMember]
        public string manualcode { get; set; }

        [DataMember]
        public string lineId { get; set; }

        [DataMember]
        public bool fromInlinneRepair { get;set; }

        [DataMember]
        public decimal PlantId { get; set; }

        [DataMember]
        public decimal PK_ID_VEH_DEFECT { get; set; }

        [DataMember]
        public bool IsSubAssy { get; set; }

        [DataMember]
        public decimal vehiclePkId { get; set; }

        public GetTransactionWebMasterIP()
        {
            suffixcode = string.Empty;
            colorcode = string.Empty;
            manualcode = string.Empty;
            lineId = string.Empty;
            fromInlinneRepair=false;
            PlantId = 0;
            PK_ID_VEH_DEFECT = 0;
            IsSubAssy = false;
            vehiclePkId = 0;
        }
    }
}
