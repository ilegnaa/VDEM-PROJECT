using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using VDEM.Lib.Database.Enumerators;

namespace VDEM.Lib.Interface.HenkatenDetails
{
    [DataContract]
    public class GetHenkatenActionDetailsIP : InputDto
    {
        [DataMember]
        public double PK_ID_HENKATEN { get; set; }

        [DataMember]
        public int henkatenSource { get; set; }
        public GetHenkatenActionDetailsIP()
        {
            PK_ID_HENKATEN = 0;
            henkatenSource = (int)Enumerators.HenkatenManagement.Source.Mobile;
        }
    }
}
