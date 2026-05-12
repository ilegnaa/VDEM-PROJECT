using System.Runtime.Serialization;
using VDEM.Lib.Database;
using System.Collections.Generic;

namespace VDEM.Lib.Interface.SpecConditionMaster
{
    [DataContract]
    public class PutSpecConditionNewListIP : InputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CONDITION> specConditionMaster { get; set; }

        public PutSpecConditionNewListIP()
        {
            specConditionMaster = new List<TB_M_SPEC_CONDITION>();
        }
    }
}
