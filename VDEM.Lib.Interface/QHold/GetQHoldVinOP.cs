using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQHoldVinOP : OutputDto
    {
        [DataMember]
         public List<TB_M_QHOLDLOG_VIN> qholdvin { get; set; }

        [DataMember]
        public List<TB_M_REASON_QHOLD> vinqhold { get; set; }


        public GetQHoldVinOP()
        {
            qholdvin = new List<TB_M_QHOLDLOG_VIN>();
            vinqhold = new List<TB_M_REASON_QHOLD>();

        }
    }
}
