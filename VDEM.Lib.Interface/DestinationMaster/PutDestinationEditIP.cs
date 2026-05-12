using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.DestinationMaster
{
    [DataContract]
    public class PutDestinationEditIP : InputDto
    {
        [DataMember]
        public TB_M_DESTINATION  DestinationMaster { get; set; }

        public PutDestinationEditIP()
        {
            DestinationMaster = new TB_M_DESTINATION();
        }
    }
}
