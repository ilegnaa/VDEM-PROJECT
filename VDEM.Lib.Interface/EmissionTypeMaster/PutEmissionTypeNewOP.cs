using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EmissionTypeMaster
{
    [DataContract]
    public class PutEmissionTypeNewOP : OutputDto
    {
        [DataMember]
        public TB_M_EMISSION_TYPE EmissionTypeMaster { get; set; }

        public PutEmissionTypeNewOP()
        {
            EmissionTypeMaster = new TB_M_EMISSION_TYPE();
        }
    }
}
