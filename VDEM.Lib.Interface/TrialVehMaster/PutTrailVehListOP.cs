using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TrialVehMaster
{
    [DataContract]
    public class PutTrialVehListOP : OutputDto
    {
        [DataMember]
        public TB_R_TRIAL_VEH_MASTER TrailVehMaster { get; set; }

        public PutTrialVehListOP()
        {
            TrailVehMaster = new TB_R_TRIAL_VEH_MASTER();
        }
    }
}
