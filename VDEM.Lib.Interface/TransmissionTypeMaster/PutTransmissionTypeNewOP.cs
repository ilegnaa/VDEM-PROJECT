using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransmissionTypeMaster
{
    [DataContract]
    public class PutTransmissionTypeNewOP : OutputDto
    {
        [DataMember]
        public TB_M_TRANSMISSION_TYPE TransmissionTypeMaster { get; set; }

        public PutTransmissionTypeNewOP()
        {
            TransmissionTypeMaster = new TB_M_TRANSMISSION_TYPE();
        }
    }
}
