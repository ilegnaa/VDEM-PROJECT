using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ProcessMaster
{
    [DataContract]
    public class PutProcessEditOP : OutputDto
    {
        [DataMember]
        public TB_M_PROCESS_MASTER processMaster { get; set; }

        public PutProcessEditOP()
        {
            processMaster = new TB_M_PROCESS_MASTER();
        }
    }
}
