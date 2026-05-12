using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleManualMaster
{
    [DataContract]
    public class PutVehicleManualAddEditIP : InputDto
    {
        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> vehManualMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_COLOR> deletedRecords { get; set; }
        public PutVehicleManualAddEditIP()
        {
            vehManualMaster = new List<TB_M_MANUAL_SFX_MAP>();
            deletedRecords = new List<TB_M_MODEL_COLOR>();
        }
    }
}
