using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecElementMaster
{
    [DataContract]
    public class GetSpecElementMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_ELEMENT_MASTER> specElementMaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }


        public GetSpecElementMasterOP()
        {
            specElementMaster = new List<TB_M_SPEC_ELEMENT_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
