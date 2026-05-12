using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ProcessWiseHenkathenStatus
{
    [DataContract]
    public class GetProcessWiseHenkathenListIP : InputDto
    {
        [DataMember]
        public string processPkId { get; set; }

        [DataMember]
        public string divisionPkId { get; set; }

        [DataMember]
        public string plantPkId { get; set; }

        [DataMember]
        public string linePkId { get; set; }

        [DataMember]
        public string shiftPkId { get; set; }

        [DataMember]
        public string groupPkId { get; set; }

        [DataMember]
        public string createdDate { get; set; } // Add createdDate to filter by date

        public GetProcessWiseHenkathenListIP()
        {
            plantPkId = string.Empty;
            divisionPkId = string.Empty;
            linePkId = string.Empty;
            groupPkId = string.Empty;
            processPkId = string.Empty;
            shiftPkId = string.Empty;
            createdDate = string.Empty;
        }
    }
}
