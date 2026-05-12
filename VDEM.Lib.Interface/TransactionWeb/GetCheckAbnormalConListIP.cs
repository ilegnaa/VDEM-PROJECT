using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetCheckAbnormalConListIP : InputDto
    {
        [DataMember]
        public string processPkId { get; set; }

        [DataMember]
        public string suffixPkId { get; set; }

        [DataMember]
        public string colorPkId { get; set; }

        [DataMember]
        public string areaPkId { get; set; }

        [DataMember]
        public string manualPkId { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public decimal PK_ID_VEHICLE { get; set; }

        public GetCheckAbnormalConListIP()
        {
            colorPkId = string.Empty;
            suffixPkId = string.Empty;
            processPkId = string.Empty;
            areaPkId = string.Empty;
            manualPkId = string.Empty;
            applicationPath = string.Empty;
            PK_ID_VEHICLE = 0;
        }
    }
}
