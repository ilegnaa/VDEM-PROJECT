using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.GroupMaster
{
    [DataContract]
    public class PutGroupEditIP : InputDto
    {
        [DataMember]
        public TB_M_GROUP_MASTER groupMaster { get; set; }

        public PutGroupEditIP()
        {
            groupMaster = new TB_M_GROUP_MASTER();
        }
    }
}
