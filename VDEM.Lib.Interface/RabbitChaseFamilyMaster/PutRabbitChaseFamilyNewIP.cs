using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;


namespace VDEM.Lib.Interface.RabbitChaseFamilyMaster
{
    [DataContract]
    public class PutRabbitChaseFamilyNewIP : InputDto
    {
        [DataMember]
        public List<string> process { get; set; }

        [DataMember]
        public string plantName { get; set; }

        [DataMember]
        public string divisionCode { get; set; }

        [DataMember]
        public List<TB_M_RABBITCHASE_FAMILY> rabbitChaseFamily { get; set; }

        public PutRabbitChaseFamilyNewIP()
        {
            process = new List<string>();
            plantName = string.Empty;
            divisionCode = string.Empty;
            rabbitChaseFamily = new List<TB_M_RABBITCHASE_FAMILY>();
        }
    }
}
