using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class PutReasonQholdNewOP : OutputDto
    {
        [DataMember]
        public TB_M_REASON_QHOLD reasonQhold { get; set; }

        [DataMember]
        public List<TB_M_QHOLDLOG_VIN> VinDetails { get; set; }

        public PutReasonQholdNewOP()
        {
            reasonQhold = new TB_M_REASON_QHOLD();
            VinDetails = new List<TB_M_QHOLDLOG_VIN>();
        }
    }
}
