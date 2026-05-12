using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.Process_WiseHenkathenStatus
{
    public class GetProcessWiseHenkathenStatusListForDownloadOP : OutputDto
    {
        [DataMember]
        public List<processwisehenkathen> processwiseMaster { get; set; }

        public GetProcessWiseHenkathenStatusListForDownloadOP()
        {
            processwiseMaster = new List<processwisehenkathen>();
        }

        public class processwisehenkathen
        {
            public string PlantName { get; set; }
            public string DivisionName { get; set; }
            public string Shift { get; set; }
            public string GroupName { get; set; }
            public string MfgLine { get; set; }
            public string MfgProcess { get; set; }
            public string isActive { get; set; }


        }
    }
}
