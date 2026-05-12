using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HenkatenManagement
{

    [DataContract]
    public class GetProcessListOP : OutputDto
    {
        [DataMember]
        public List<HenkatenProcessDetails> henkatenProcessDetails { get; set; }
        [DataMember]
        public bool isAPIResponseValid { get; set; }
        [DataMember]
        public List<OpenHenkaten> openHenkaten { get; set; }


        public GetProcessListOP()
        {
            isAPIResponseValid = false;
            henkatenProcessDetails = new List<HenkatenProcessDetails>();
            openHenkaten = new List<OpenHenkaten>();


        }
    }
    [DataContract]
    public class HenkatenProcessDetails
    {
        [DataMember]
        public decimal PK_ID_PROCESS { get; set; }
        [DataMember]
        public string Process_Name { get; set; }
        [DataMember]
        public string Henkaten_Status { get; set; }
      
        
        public HenkatenProcessDetails()
        {
            PK_ID_PROCESS = 0;
            Process_Name = string.Empty;
            Henkaten_Status = string.Empty;
        }
    }
    [DataContract]
    public class OpenHenkaten
    {
        [DataMember]
        public decimal PK_ID_PROCESS { get; set; }
        [DataMember]
        public string Process_Name { get; set; }
        [DataMember]
        public string Henkaten_Reg_No { get; set; }
        [DataMember]
        public string Henkaten_Description { get; set; }
        [DataMember]
        public decimal PK_ID_PREV_HENKATEN { get; set; }
        public OpenHenkaten()
        {
            PK_ID_PROCESS = 0;
            Henkaten_Reg_No = string.Empty;
            Henkaten_Description = string.Empty;
            Process_Name = string.Empty;
            PK_ID_PREV_HENKATEN = 0;
        }

    }
  

}

