using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class GetVehicleManualBasedonConOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> manualMaster { get; set; }

        public GetVehicleManualBasedonConOP()
        {
            manualMaster = new List<TB_M_MANUAL_SFX_MAP>();
        }
    }
}
