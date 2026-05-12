using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransmissionTypeMaster
{
    [DataContract]
    public class PutTransmissionTypeNewIP : InputDto
    {
        [DataMember]
        public TB_M_TRANSMISSION_TYPE TransmissionTypeMaster { get; set; }

        public PutTransmissionTypeNewIP()
        {
            TransmissionTypeMaster = new TB_M_TRANSMISSION_TYPE();
        }
    }
}
