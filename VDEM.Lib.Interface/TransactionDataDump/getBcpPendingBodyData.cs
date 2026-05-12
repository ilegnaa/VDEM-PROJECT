using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransactionDataDump
{
    [DataContract]
    /* public class getBcpPendingBodyData : OutputDto
     {
         [DataMember]
         public List<bcpBody> bcpBodyData { get; set; }

         public getBcpPendingBodyData()
         {
             bcpBodyData = new List<bcpBody>();
         }
     }*/

    public class getBcpPendingBodyData : InputDto
    {
        [DataMember]
        public string lineID { get; set; }
        [DataMember]
        public string lineName { get; set; }
        [DataMember]
        public string lineCode { get; set; }
        [DataMember]
        public List<decimal> processID { get; set; }
        [DataMember]
        public List<string> processName { get; set; }
        public getBcpPendingBodyData()
        {
            lineID = string.Empty;
            lineName = string.Empty;
            lineCode = string.Empty;
            processID = new List<decimal>();
            processName = new List<string>();

        }
    }
}