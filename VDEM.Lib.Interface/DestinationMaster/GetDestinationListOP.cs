using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DestinationMaster
{
    [DataContract]
    public class GetDestinationListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_DESTINATION> DestinationMaster { get; set; }

        public GetDestinationListOP()
        {
            DestinationMaster = new List<TB_M_DESTINATION>();
        }
    }
}
