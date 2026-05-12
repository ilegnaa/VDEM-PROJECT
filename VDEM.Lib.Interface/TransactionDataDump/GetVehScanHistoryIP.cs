using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    public class GetVehScanHistoryIP : InputDto
    {
        [DataMember]
        public string VinNo { get; set; }

        public GetVehScanHistoryIP()
        {
            VinNo = string.Empty;
        }
    }
}
