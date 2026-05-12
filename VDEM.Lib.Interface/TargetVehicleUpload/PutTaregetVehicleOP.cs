using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.TargetVehicleUpload
{
    [DataContract]
    public class PutTaregetVehicleOP : OutputDto
    {
        [DataMember]
        public List<TB_R_TARGET_VEH> targetVehList { get; set; }

        public PutTaregetVehicleOP()
        {
            targetVehList = new List<TB_R_TARGET_VEH>();
        }
    }
}
