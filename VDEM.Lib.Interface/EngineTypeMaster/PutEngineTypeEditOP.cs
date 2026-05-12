using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EngineTypeMaster
{
    [DataContract]
    public class PutEngineTypeEditOP : OutputDto
    {
        [DataMember]
        public TB_M_ENGINE_TYPE engineTypeMaster { get; set; }

        public PutEngineTypeEditOP()
        {
            engineTypeMaster = new TB_M_ENGINE_TYPE();
        }
    }
}
