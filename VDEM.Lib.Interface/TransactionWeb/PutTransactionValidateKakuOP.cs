using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionWeb
{
    [DataContract]
    public class PutTransactionValidateKakuOP : OutputDto
    {
        [DataMember]
        public List<PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public bool isCompleted { get; set; }

        public PutTransactionValidateKakuOP()
        {
            processMaster = new List<PROCESS_MASTER>();
            isCompleted = false;
        }
    }

    public class PROCESS_MASTER
    {
        public string PROCESS_NAME { get; set; }

        public PROCESS_MASTER()
        {
            PROCESS_NAME = string.Empty;
        }
    }
}
