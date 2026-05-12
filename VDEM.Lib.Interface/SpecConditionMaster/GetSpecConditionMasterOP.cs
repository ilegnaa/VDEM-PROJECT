using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecConditionMaster
{
    [DataContract]
    public class GetSpecConditionMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CONDITION> specConditionMaster { get; set; }

        public GetSpecConditionMasterOP()
        {
            specConditionMaster = new List<TB_M_SPEC_CONDITION>();
        }
    }
}
