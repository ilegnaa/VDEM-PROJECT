using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransmissionTypeMaster
{
    [DataContract]
    public class GetTransmissionTypeDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_TRANSMISSION_TYPE TransmissionTypeMaster { get; set; }

        public GetTransmissionTypeDetailOP()
        {
            TransmissionTypeMaster = new TB_M_TRANSMISSION_TYPE();
        }
    }
}
