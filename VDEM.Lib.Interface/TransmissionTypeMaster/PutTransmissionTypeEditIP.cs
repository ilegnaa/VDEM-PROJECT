using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransmissionTypeMaster
{
    [DataContract]
    public class PutTransmissionTypeEditIP : InputDto
    {
        [DataMember]
        public TB_M_TRANSMISSION_TYPE  TransmissionTypeMaster { get; set; }

        public PutTransmissionTypeEditIP()
        {
            TransmissionTypeMaster = new TB_M_TRANSMISSION_TYPE();
        }
    }
}
