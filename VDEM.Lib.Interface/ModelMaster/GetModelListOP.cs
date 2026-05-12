using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelMaster
{
    [DataContract]
    public class GetModelListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }
        
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        public GetModelListOP()
        {
            modelMaster = new List<TB_M_MODEL_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
