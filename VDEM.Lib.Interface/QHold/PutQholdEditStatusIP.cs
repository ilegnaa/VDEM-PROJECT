using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class PutQholdEditStatusIP:InputDto
    {
        [DataMember]
        public decimal PK_ID { get; set; }
        [DataMember]
        public string QHOLD_STATUS { get; set; }
        [DataMember]
        public string UPDATE_BY { get; set; }

        public PutQholdEditStatusIP()
        {
            PK_ID = 0;
            QHOLD_STATUS = string.Empty;
            UPDATE_BY = string.Empty;
        }
    }
}
