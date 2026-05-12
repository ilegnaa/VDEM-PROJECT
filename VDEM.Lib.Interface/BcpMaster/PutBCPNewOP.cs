using System;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.BcpMaster
{
    [DataContract]
    public class PutBCPNewOP : OutputDto
    {

        public PutBCPNewOP()
        {

        }
    }

    [DataContract]
    public class processDetails
    {
        
        public decimal PK_ID { get; set; }
        public decimal PK_ID_PROCESS { get; set; }
        public int IS_CLOSED { get; set; }
        public string REINSPECTION_DECISION { get; set; }

        public processDetails()
        {
        }
    }
}
