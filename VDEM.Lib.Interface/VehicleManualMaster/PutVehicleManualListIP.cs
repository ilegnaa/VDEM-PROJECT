using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class PutVehicleManualListIP : InputDto
    {
        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> vehManualMaster { get; set; }

        public PutVehicleManualListIP()
        {
            vehManualMaster = new List<TB_M_MANUAL_SFX_MAP>();
        }
    }
}
