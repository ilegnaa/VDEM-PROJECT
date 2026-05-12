using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransmissionTypeMaster
{
    [DataContract]
    public class PutTransmissionTypeEditOP : OutputDto
    {
        [DataMember]
        public TB_M_TRANSMISSION_TYPE TransmissionTypeMaster { get; set; }

        public PutTransmissionTypeEditOP()
        {
            TransmissionTypeMaster = new TB_M_TRANSMISSION_TYPE();
        }
    }
}
