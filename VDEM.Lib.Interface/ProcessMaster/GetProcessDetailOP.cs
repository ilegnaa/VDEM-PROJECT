using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMaster
{
    [DataContract]
    public class GetProcessDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_PROCESS_MASTER processMaster { get; set; }

        public GetProcessDetailOP()
        {
            processMaster = new TB_M_PROCESS_MASTER();
        }
    }
}
