using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.Interface.HenkatenManagement
{

    [DataContract]
    public class DeclareNoHenkatenIP : InputDto
    {
        [DataMember]
        public List<decimal> PK_ID_PROCESS { get; set; }
        public int shiftID { get; set; }
        public string divisionCode { get; set; }
      
        public int SOURCE { get; set; }
        public DeclareNoHenkatenIP()
        {
            PK_ID_PROCESS = new List<decimal>();
            shiftID = 0;
            divisionCode = string.Empty;
            SOURCE = (int)Enumerators.HenkatenManagement.Source.WebDeclared;


        }
    }
        

 }


       
    
   

