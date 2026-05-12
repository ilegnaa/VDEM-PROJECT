using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DestinationMaster
{
    [DataContract]
    public class GetDestinationMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DESTINATION> DestinationMaster { get; set; }


        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetDestinationMasterOP()
        {
            DestinationMaster = new List<TB_M_DESTINATION>();
        }
    }
}
