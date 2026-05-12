using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutTransactionWebRevertIP : InputDto
    {
        [DataMember]
        public List<string> vehDefectPkid { get; set; }

        public PutTransactionWebRevertIP()
        {
            vehDefectPkid = new List<string>();
        }
    }
}
