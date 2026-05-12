using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    public class GetIQPRDetailsIP : InputDto
    {
        [DataMember]
        public List<decimal> pkId { get; set; }

        public GetIQPRDetailsIP()
        {
            pkId = new List<decimal>();
        }
    }
}
