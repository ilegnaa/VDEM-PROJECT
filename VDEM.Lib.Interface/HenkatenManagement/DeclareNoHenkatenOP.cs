using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenManagement
{

    [DataContract]
    public class DeclareNoHenkatenOP : OutputDto
    {
        [DataMember]
        public List<OpenHenkatenDetails> openHenkatenDetails { get; set; }

        [DataMember]
        public List<CurentHenkatenDetails> CurentHenkatenDetails { get; set; }
        public DeclareNoHenkatenOP()
        {
            openHenkatenDetails = new List<OpenHenkatenDetails>();
            CurentHenkatenDetails = new List<CurentHenkatenDetails>();

        }
    }
    [DataContract]
    public class OpenHenkatenDetails
    {
        [DataMember]
        public decimal PK_ID_PROCESS { get; set; }
        [DataMember]
        public string PROCESS_NAME { get; set; }
        [DataMember]
        public string HENKATEN_REG_NO { get; set; }
        [DataMember]
        public string HENKATEN_DESCRIPTION { get; set; }
      

        public OpenHenkatenDetails()
        {
            PK_ID_PROCESS = 0;
            PROCESS_NAME = string.Empty;
            HENKATEN_REG_NO = string.Empty;
            HENKATEN_DESCRIPTION = string.Empty;

        }
    }
    [DataContract]
    public class CurentHenkatenDetails
    {
        [DataMember]
        public decimal PK_ID_PROCESS { get; set; }
        [DataMember]
        public string HENKATEN_REG_NO { get; set; }
        [DataMember]
        public bool IS_HENKATHEN_DECLARED { get; set; }
        [DataMember]
        public bool IS_CLOSED { get;set; }
        [DataMember]
        public decimal PK_ID_DIVISION { get; set; }
        public CurentHenkatenDetails()
        {
            PK_ID_PROCESS = 0;
            HENKATEN_REG_NO = string.Empty;
            IS_HENKATHEN_DECLARED= false;
            IS_CLOSED = false;
            PK_ID_DIVISION = 0;
        }
    }

}
