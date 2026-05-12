using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class GetVehicleManualDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_MANUAL_SFX_MAP vehManualMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> ManualCodes { get; set; }

        public GetVehicleManualDetailOP()
        {
            vehManualMaster = new TB_M_MANUAL_SFX_MAP();
            ManualCodes = new List<TB_M_MANUAL_SFX_MAP>();
        }
    }
}
