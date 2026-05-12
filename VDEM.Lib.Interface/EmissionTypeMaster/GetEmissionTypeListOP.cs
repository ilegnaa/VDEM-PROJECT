using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EmissionTypeMaster
{
    [DataContract]
    public class GetEmissionTypeListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_EMISSION_TYPE> EmissionTypeMaster { get; set; }

        public GetEmissionTypeListOP()
        {
            EmissionTypeMaster = new List<TB_M_EMISSION_TYPE>();
        }
    }
}
