using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutTransactionWebEditIP : InputDto
    {
        [DataMember]
        public string vinNo { get; set; }

        [DataMember]
        public string pkId { get; set; }

        public PutTransactionWebEditIP()
        {
            vinNo = string.Empty;
            pkId = string.Empty;
        }
    }
}
