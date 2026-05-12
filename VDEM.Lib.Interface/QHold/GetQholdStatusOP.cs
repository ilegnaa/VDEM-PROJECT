using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQholdStatusOP: OutputDto
    {
        [DataMember]
        public List<VW_R_VEHICLE> vehicleView { get; set; }

        [DataMember]
        public List<VW_R_VEH_PR_SCAN_HIST> scanMaster { get; set; }

        public GetQholdStatusOP()
        {
            vehicleView = new List<VW_R_VEHICLE>();
            scanMaster = new List<VW_R_VEH_PR_SCAN_HIST>();
        }
    }
}
