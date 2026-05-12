using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class PutVehicleManualNewIP : InputDto
    {
        [DataMember]
        public TB_M_MANUAL_SFX_MAP vehManualMaster { get; set; }

        public PutVehicleManualNewIP()
        {
            vehManualMaster = new TB_M_MANUAL_SFX_MAP();
        }
    }
}
