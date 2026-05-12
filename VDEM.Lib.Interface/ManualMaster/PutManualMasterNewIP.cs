using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ManualMaster
{
    [DataContract]
    public class PutManualMasterNewIP : InputDto
    {
        [DataMember]
        public TB_M_MANUAL_MASTER ManualMaster { get; set; }

        public PutManualMasterNewIP()
        {
            ManualMaster = new TB_M_MANUAL_MASTER();
        }
    }
}
