using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DestinationMaster
{
    [DataContract]
    public class GetDestinationDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_DESTINATION DestinationMaster { get; set; }

        public GetDestinationDetailOP()
        {
            DestinationMaster = new TB_M_DESTINATION();
        }
    }
}
