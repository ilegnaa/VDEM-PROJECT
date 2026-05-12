using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SystemMaster
{
    [DataContract]
    public class GetSystemDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_SYSTEM_MASTER systemMaster{ get; set; }

        public GetSystemDetailOP()
        {
            systemMaster = new TB_M_SYSTEM_MASTER();
        }
    }
}
