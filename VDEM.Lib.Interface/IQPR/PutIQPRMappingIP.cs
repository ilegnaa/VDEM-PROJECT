using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    [DataContract]
    public class PutIQPRMappingIP : InputDto
    {
        [DataMember]
        public List<TB_M_IQPR_MAPPING> iqprMap { get; set; }

        [DataMember]
        public string iqprId { get; set; }

        [DataMember]
        public List<decimal> deleteIds { get; set; }

        [DataMember]
        public TB_M_IQPR_TRANSACTION iqprTransaction { get; set; }

        public PutIQPRMappingIP()
        {
            iqprMap = new List<TB_M_IQPR_MAPPING>();
            iqprId = string.Empty;
            deleteIds = new List<decimal>();
            iqprTransaction = new TB_M_IQPR_TRANSACTION();
        }
    }
}
