using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class PutVehicleManualEditIP : InputDto
    {
        [DataMember]
        public TB_M_MANUAL_SFX_MAP vehManualMaster { get; set; }

        public PutVehicleManualEditIP()
        {
            vehManualMaster = new TB_M_MANUAL_SFX_MAP();
        }
    }
}
