using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EmissionTypeMaster
{
    [DataContract]
    public class GetEmissionTypeMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_EMISSION_TYPE> EmissionTypeMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetEmissionTypeMasterOP()
        {
            EmissionTypeMaster = new List<TB_M_EMISSION_TYPE>();
        }
    }
}
