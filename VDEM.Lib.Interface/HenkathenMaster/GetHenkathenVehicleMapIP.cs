using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkathenMaster
{
    public class GetHenkathenVehicleMapIP : InputDto
    {
        [DataMember]
        public bool isSubAssy { get; set; }
        [DataMember]
        public string vehVin { get; set; }

        public GetHenkathenVehicleMapIP()
        {
            isSubAssy = false;
            vehVin = string.Empty;
        }
    }
}
