using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class GetLineEndScanDetailsIP : InputDto
    {
        [DataMember]
        public string vehiclePkId { get; set; }

        [DataMember]
        public int Divisionid { get; set; }

        public GetLineEndScanDetailsIP()
        {
            vehiclePkId = string.Empty;
            Divisionid = 0;
        }
    }
}
