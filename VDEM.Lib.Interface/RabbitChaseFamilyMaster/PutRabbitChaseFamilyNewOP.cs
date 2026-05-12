using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.RabbitChaseFamilyMaster
{
    [DataContract]
    public class PutRabbitChaseFamilyNewOP : OutputDto
    {
        [DataMember]
        public TB_M_RABBITCHASE_FAMILY rabbitChaseFamily { get; set; }

        public PutRabbitChaseFamilyNewOP()
        {
            rabbitChaseFamily = new TB_M_RABBITCHASE_FAMILY();
        }
    }
}
