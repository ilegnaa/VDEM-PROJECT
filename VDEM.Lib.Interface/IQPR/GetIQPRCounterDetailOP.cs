using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class GetIQPRCounterDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_IQPR_COUNTERMEASURE> iqprCounter { get; set; }

        [DataMember]
        public TB_M_IQPR_STATUS iqprStatus { get; set; }

        [DataMember]
        public IQPR_HEADER_DATA headerData { get; set; }

        [DataMember]
        public string shiftCode { get; set; }

        [DataMember]
        public List<TB_M_CALENDER_MASTER> Calendermaster { get; set; }

        [DataMember]
        public decimal shiftID { get; set; }

        public GetIQPRCounterDetailOP()
        {
            iqprCounter = new List<TB_M_IQPR_COUNTERMEASURE>();
            iqprStatus = new TB_M_IQPR_STATUS();
            headerData = new IQPR_HEADER_DATA();
            shiftCode = string.Empty;
            shiftID = 0;
            Calendermaster = new List<TB_M_CALENDER_MASTER>();
        }
    }
}
