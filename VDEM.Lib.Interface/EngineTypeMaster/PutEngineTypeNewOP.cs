using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EngineTypeMaster
{
    [DataContract]
    public class PutEngineTypeNewOP : OutputDto
    {
        [DataMember]
        public TB_M_ENGINE_TYPE engineTypeMaster { get; set; }

        public PutEngineTypeNewOP()
        {
            engineTypeMaster = new TB_M_ENGINE_TYPE();
        }
    }
}
