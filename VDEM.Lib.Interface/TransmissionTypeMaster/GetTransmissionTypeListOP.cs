using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransmissionTypeMaster
{
    [DataContract]
    public class GetTransmissionTypeListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_TRANSMISSION_TYPE> TransmissionTypeMaster { get; set; }

        public GetTransmissionTypeListOP()
        {
            TransmissionTypeMaster = new List<TB_M_TRANSMISSION_TYPE>();
        }
    }
}
