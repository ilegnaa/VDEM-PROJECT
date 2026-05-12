using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TrialVehMaster
{
    [DataContract]
    public class PutTrialVehListIP : InputDto
    {
        [DataMember]
        public List<TB_R_TRIAL_VEH_MASTER> TrialVehList { get; set; }

        public PutTrialVehListIP()
        {
            TrialVehList = new List<TB_R_TRIAL_VEH_MASTER>();
        }
    }
}
