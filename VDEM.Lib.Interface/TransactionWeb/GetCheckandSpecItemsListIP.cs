using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetCheckandSpecItemsListIP : InputDto
    {
        [DataMember]
        public string processPkId { get; set; }

        [DataMember]
        public string sfxManCode { get; set; }

        [DataMember]
        public string suffixPkId { get; set; }

        [DataMember]
        public string colorPkId { get; set; }

        [DataMember]
        public string manualPkId { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public bool isFromPending { get; set; }

        [DataMember]
        public decimal PK_ID_VEHICLE { get; set; }

        [DataMember]
        public string katashikiCd { get; set; }

        public GetCheckandSpecItemsListIP()
        {
            colorPkId = string.Empty;
            suffixPkId = string.Empty;
            manualPkId = string.Empty;
            processPkId = string.Empty;
            applicationPath = string.Empty;
            isFromPending = false;
            sfxManCode = string.Empty;
            PK_ID_VEHICLE = 0;
            katashikiCd = string.Empty;
        }
    }
}
