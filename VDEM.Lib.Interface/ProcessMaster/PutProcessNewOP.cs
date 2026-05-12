using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMaster
{
    [DataContract]
    public class PutProcessNewOP : OutputDto
    {
        [DataMember]
        public TB_M_PROCESS_MASTER processMaster { get; set; }

        public PutProcessNewOP()
        {
            processMaster = new TB_M_PROCESS_MASTER();
        }
    }
}
