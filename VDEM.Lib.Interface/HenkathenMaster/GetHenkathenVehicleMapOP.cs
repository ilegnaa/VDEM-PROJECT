using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;
using VDEM.Lib.Interface.HenkatenDetails;

namespace VDEM.Lib.Interface.HenkathenMaster
{
    public class GetHenkathenVehicleMapOP : OutputDto
    {

        [DataMember]
        public bool isMapped { get; set; }

        public GetHenkathenVehicleMapOP()
        {
            isMapped = false;
        }
    }
}
