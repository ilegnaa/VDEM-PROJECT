using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkatenManagement
{
    [DataContract]
    public class MapOpenHenkatenDetailsOP:OutputDto
    {
        [DataMember]
        public List<CurentHenkatenDetails> CurrentshiftHenkatenDetails { get; set; }

        public MapOpenHenkatenDetailsOP()
        {
            CurrentshiftHenkatenDetails = new List<CurentHenkatenDetails>();
        }
    }
}
