using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System;

namespace VDEM.Lib.Interface.SpecElementMaster
{
    [DataContract]
    public class GetSpecElementListOP : OutputDto
    {

        [DataMember]
        public List<TB_M_SPEC_ELEMENT_MASTER> specElementMaster { get; set; }

        public GetSpecElementListOP()
        {
            specElementMaster = new List<TB_M_SPEC_ELEMENT_MASTER>();
        }
    }

}
