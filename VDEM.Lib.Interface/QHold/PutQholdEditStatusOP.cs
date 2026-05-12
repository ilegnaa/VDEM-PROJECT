using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class PutQholdEditStatusOP: OutputDto
    {
        [DataMember]
        public string QHOLD_STATUS { get; set; }
        [DataMember]
        public string UPDATE_BY { get; set; }
        [DataMember]
        public DateTime UPDATE_DATE { get; set; }

        public PutQholdEditStatusOP()
        {
            QHOLD_STATUS = string.Empty;
            UPDATE_BY = string.Empty;
            UPDATE_DATE = DateTime.Now;
        }
    }
    
}
