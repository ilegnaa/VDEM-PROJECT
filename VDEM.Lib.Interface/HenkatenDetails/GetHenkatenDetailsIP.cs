using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenDetails
{
    [DataContract]
    public class GetHenkatenDetailsIP : InputDto
    {
        [DataMember]
        public double PK_ID_HENKATEN { get; set; }

       
        public GetHenkatenDetailsIP()
        {
            PK_ID_HENKATEN = 0;
        }
    }
}
