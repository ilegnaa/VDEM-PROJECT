using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.HandleTypeMaster
{
    [DataContract]
    public class GetHandleTypeMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_HANDLE_TYPE> HandleTypeMaster { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }


        public GetHandleTypeMasterOP()
        {
            HandleTypeMaster = new List<TB_M_HANDLE_TYPE>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
