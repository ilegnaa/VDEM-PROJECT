using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SystemMaster
{
    [DataContract]
    public class GetSystemListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SYSTEM_MASTER> systemMaster{ get; set; }

        public GetSystemListOP()
        {
            systemMaster = new List<TB_M_SYSTEM_MASTER>();
        }
    }
}
