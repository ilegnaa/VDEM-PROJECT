using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ManualMaster
{
    [DataContract]
    public class GetManualMasterDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_MANUAL_MASTER ManualMaster { get; set; }

        public GetManualMasterDetailOP()
        {
            ManualMaster = new TB_M_MANUAL_MASTER();
        }
    }
}
