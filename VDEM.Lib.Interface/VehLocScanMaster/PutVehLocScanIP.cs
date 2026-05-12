using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehLocScanMaster
{
    [DataContract]
    public class PutVehLocScanIP : InputDto
    {
        [DataMember]

      //  public  TB_R_VEH_LOC_SCAN VehLocScan { get; set; }

        public TB_R_VEHICLE VehicleLocation { get; set; }
        public PutVehLocScanIP() {
         //   VehLocScan = new TB_R_VEH_LOC_SCAN();
            VehicleLocation = new TB_R_VEHICLE();
        }

    }
}
