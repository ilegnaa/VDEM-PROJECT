using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.RabbitChaseFamilyMaster
{
    [DataContract]
    public class GetRabbitChaseFamilyDetailOP : OutputDto
    {
        [DataMember]
        public List<TB_M_RABBITCHASE_FAMILY> rabbitChaseFamilyMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        public GetRabbitChaseFamilyDetailOP()
        {
            rabbitChaseFamilyMaster = new List<TB_M_RABBITCHASE_FAMILY>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
        }
    }
}
