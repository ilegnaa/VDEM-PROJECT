using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EngineTypeMaster
{
    [DataContract]
    public class PutEngineTypeEditIP : InputDto
    {
        [DataMember]
        public TB_M_ENGINE_TYPE  engineTypeMaster { get; set; }

        public PutEngineTypeEditIP()
        {
            engineTypeMaster = new TB_M_ENGINE_TYPE();
        }
    }
}
