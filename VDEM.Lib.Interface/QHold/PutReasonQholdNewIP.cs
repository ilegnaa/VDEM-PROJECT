using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System.Collections.Generic;


namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class PutReasonQholdNewIP : InputDto
    {
        [DataMember]
        public TB_M_REASON_QHOLD reasonQhold { get; set; }

        [DataMember]
        public string QholdImagePath { get; set; }

        [DataMember]
        public string shopCode { get; set; }

        [DataMember]
        public int shiftID { get; set; }

        [DataMember]
        public List<TB_M_QHOLDLOG_VIN> VinDetails { get; set; }

        public PutReasonQholdNewIP()
        {
            reasonQhold = new TB_M_REASON_QHOLD();
            QholdImagePath = string.Empty;
            shopCode = string.Empty;
            shiftID = 0;
            VinDetails = new List<TB_M_QHOLDLOG_VIN>();
        }
    }
}
