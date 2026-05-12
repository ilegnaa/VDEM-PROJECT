using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EmissionTypeMaster
{
    [DataContract]
    public class PutEmissionTypeNewIP : InputDto
    {
        [DataMember]
        public TB_M_EMISSION_TYPE EmissionTypeMaster { get; set; }

        public PutEmissionTypeNewIP()
        {
            EmissionTypeMaster = new TB_M_EMISSION_TYPE();
        }
    }
}
