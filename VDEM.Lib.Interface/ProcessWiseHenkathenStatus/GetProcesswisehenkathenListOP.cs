using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.ProcessWiseHenkathenStatus
{
    [DataContract]
    public class GetProcessWiseHenkathenListOP : OutputDto
    {
        [DataMember]
        public List<PROCESS_WISE_HENKATEN> processWiseHenkaten { get; set; }

        public GetProcessWiseHenkathenListOP()
        {
            processWiseHenkaten = new List<PROCESS_WISE_HENKATEN>();
        }
    }

    [DataContract]
    public class PROCESS_WISE_HENKATEN
    {
        [DataMember]
        public decimal PK_ID_PLANT { get; set; }

        [DataMember]
        public decimal PK_ID_DIVISION { get; set; }

        [DataMember]
        public decimal PK_ID_LINE { get; set; }

        [DataMember]
        public decimal PK_ID_GROUP { get; set; }

        [DataMember]
        public decimal PK_ID_SHIFT { get; set; }

        [DataMember]
        public decimal PK_ID_PROCESS { get; set; }

        [DataMember]
        public string HENKATEN_REG_NO { get; set; }

        [DataMember]
        public string HENKATEN_DESCRIPTION { get; set; }

        [DataMember]
        public string HENKATEN_ACTION { get; set; }

        [DataMember]
        public string CREATED_BY { get; set; }

        [DataMember]
        public DateTime? CREATED_DATE { get; set; }

        [DataMember]
        public string IS_CLOSED { get; set; }
    }
}
