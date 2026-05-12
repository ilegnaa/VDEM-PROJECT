using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class PutVehicleManualNewOP : OutputDto
    {
        [DataMember]
        public TB_M_MANUAL_SFX_MAP vehManualMaster { get; set; }

        public PutVehicleManualNewOP()
        {
            vehManualMaster = new TB_M_MANUAL_SFX_MAP();
        }
    }
}
