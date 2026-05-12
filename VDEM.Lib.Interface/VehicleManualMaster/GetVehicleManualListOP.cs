using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class GetVehicleManualListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> vehManualMaster { get; set; }

        public GetVehicleManualListOP()
        {
            vehManualMaster = new List<TB_M_MANUAL_SFX_MAP>();
        }
    }
}
