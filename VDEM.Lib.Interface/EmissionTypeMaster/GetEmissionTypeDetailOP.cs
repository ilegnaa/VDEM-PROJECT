using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EmissionTypeMaster
{
    [DataContract]
    public class GetEmissionTypeDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_EMISSION_TYPE EmissionTypeMaster { get; set; }

        public GetEmissionTypeDetailOP()
        {
            EmissionTypeMaster = new TB_M_EMISSION_TYPE();
        }
    }
}
