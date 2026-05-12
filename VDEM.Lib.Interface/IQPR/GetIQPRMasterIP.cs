using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.IQPR
{
    public class GetIQPRMasterIP : InputDto
    {
        [DataMember]
        public int DivisionID { get; set; }
        public GetIQPRMasterIP()
        {

        }
    }
}
