using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DestinationMaster
{
    [DataContract]
    public class PutDestinationEditOP : OutputDto
    {
        [DataMember]
        public TB_M_DESTINATION DestinationMaster { get; set; }

        public PutDestinationEditOP()
        {
            DestinationMaster = new TB_M_DESTINATION();
        }
    }
}
