using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.EngineTypeMaster
{
    [DataContract]
    public class GetEngineTypeDetailOP : OutputDto
    {
        [DataMember]
        public TB_M_ENGINE_TYPE engineMainMaster { get; set; }

        public GetEngineTypeDetailOP()
        {
            engineMainMaster = new TB_M_ENGINE_TYPE();
        }
    }
}
