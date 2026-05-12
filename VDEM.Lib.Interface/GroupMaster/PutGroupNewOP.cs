using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.GroupMaster
{
    [DataContract]
    public class PutGroupNewOP : OutputDto
    {
        [DataMember]
        public TB_M_GROUP_MASTER groupMaster { get; set; }

        public PutGroupNewOP()
        {
            groupMaster = new TB_M_GROUP_MASTER();
        }
    }
}
