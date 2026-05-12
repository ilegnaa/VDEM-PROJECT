using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System;

namespace VDEM.Lib.Interface.VinmsSearch
{
    [DataContract]
    public class GetPDFDownloadOP : OutputDto
    {
        [DataMember]
        public  string filePath { get; set; }

        [DataMember]
        public List<TB_R_VEHICLE> vehicleMaster { get; set; }

        public GetPDFDownloadOP()
        {
            filePath = string.Empty;
            vehicleMaster = new List<TB_R_VEHICLE>();
        }
    }

}
