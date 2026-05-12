using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EmissionTypeMaster
{
    [DataContract]
    public class PutEmissionTypeEditOP : OutputDto
    {
        [DataMember]
        public TB_M_EMISSION_TYPE EmissionTypeMaster { get; set; }

        public PutEmissionTypeEditOP()
        {
            EmissionTypeMaster = new TB_M_EMISSION_TYPE();
        }
    }
}
