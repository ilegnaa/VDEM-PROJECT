using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ManualMaster
{
    [DataContract]
    public class PutManualMasterNewOP : OutputDto
    {
        [DataMember]
        public TB_M_MANUAL_MASTER ManualMaster { get; set; }

        public PutManualMasterNewOP()
        {
            ManualMaster = new TB_M_MANUAL_MASTER();
        }
    }
}
