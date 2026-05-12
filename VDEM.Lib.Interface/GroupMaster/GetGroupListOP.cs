using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.GroupMaster
{
    [DataContract]
    public class GetGroupListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_GROUP_MASTER> groupMaster { get; set; }

        public GetGroupListOP()
        {
            groupMaster = new List<TB_M_GROUP_MASTER>();
        }
    }
}
