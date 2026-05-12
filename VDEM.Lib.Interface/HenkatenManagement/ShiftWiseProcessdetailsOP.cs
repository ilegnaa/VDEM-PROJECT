using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenManagement
{
    [DataContract]
    public class ShiftWiseProcessdetailsOP:OutputDto
    {
        [DataMember]
        public List<ShiftHenkatenDetails> CurrentShiftHenkatenDetails { get; set; }
        [DataMember]
        public List<ShiftHenkatenDetails> OpenHenkatenList { get; set; }  
        public ShiftWiseProcessdetailsOP()
        {
            CurrentShiftHenkatenDetails = new List<ShiftHenkatenDetails>();
            OpenHenkatenList = new List<ShiftHenkatenDetails>();

        }
       
    }
    [DataContract]
    public class ShiftHenkatenDetails
    {
        [DataMember]
        public decimal PK_ID { get;set; }
        [DataMember]
        public decimal PK_ID_PROCESS { get; set; }
        [DataMember]
        public string HENKATEN_REG_NO { get; set; }
        [DataMember]
        public bool IS_HENKATHEN_DECLARED { get; set; }
        [DataMember]
        public bool IS_CLOSED { get; set; }
        [DataMember]
        public decimal PK_ID_DIVISION { get; set; }
        [DataMember]
        public string HENKATEN_DESCRIPTION { get;set; }
        public ShiftHenkatenDetails()
        {
            PK_ID_PROCESS = 0;
            HENKATEN_REG_NO = string.Empty;
            IS_HENKATHEN_DECLARED = false;
            IS_CLOSED = false;
            PK_ID_DIVISION = 0;
            HENKATEN_DESCRIPTION = string.Empty;
        }
    }

}
