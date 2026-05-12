using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRCounterNewOP : OutputDto
    {
        [DataMember]
        public TB_M_IQPR_COUNTERMEASURE iqprCounter { get; set; }

        public PutIQPRCounterNewOP()
        {
            iqprCounter = new TB_M_IQPR_COUNTERMEASURE();
        }
    }
}
