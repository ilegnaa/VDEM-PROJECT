using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HenkatenDetails
{
    [DataContract]
    public class GetHenkatenDetailsOP : OutputDto
    {
        
        [DataMember]
        public TB_M_HENKATEN_DETAILS tB_M_HENKATEN_DETAILS { get; set; } // Updated property type

        [DataMember]
        public bool isAPIResponseValid { get; set; }

        public GetHenkatenDetailsOP()
        {

            isAPIResponseValid = false;
        }
    }
}

