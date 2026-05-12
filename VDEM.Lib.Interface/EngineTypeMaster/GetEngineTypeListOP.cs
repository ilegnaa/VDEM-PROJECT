using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EngineTypeMaster
{
    [DataContract]
    public class GetEngineTypeListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_ENGINE_TYPE> engineTypeMaster { get; set; }

        public GetEngineTypeListOP()
        {
            engineTypeMaster = new List<TB_M_ENGINE_TYPE>();
        }
    }
}
