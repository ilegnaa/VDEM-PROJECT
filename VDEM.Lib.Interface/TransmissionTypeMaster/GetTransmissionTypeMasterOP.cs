using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TransmissionTypeMaster
{
    [DataContract]
    public class GetTransmissionTypeMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_TRANSMISSION_TYPE> TransmissionTypeMaster { get; set; }


        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetTransmissionTypeMasterOP()
        {
            TransmissionTypeMaster = new List<TB_M_TRANSMISSION_TYPE>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
