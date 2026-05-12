using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMaster
{
    [DataContract]
    public class PutProcessNewIP : InputDto
    {
        [DataMember]
        public TB_M_PROCESS_MASTER processMaster { get; set; }

        public PutProcessNewIP()
        {
            processMaster = new TB_M_PROCESS_MASTER();
        }
    }
}
