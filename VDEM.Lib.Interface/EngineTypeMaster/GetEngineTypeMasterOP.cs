using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EngineTypeMaster
{
    [DataContract]
    public class GetEngineTypeMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_ENGINE_TYPE> engineTypeMaster { get; set; }



        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetEngineTypeMasterOP()
        {
            engineTypeMaster = new List<TB_M_ENGINE_TYPE>();

            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
