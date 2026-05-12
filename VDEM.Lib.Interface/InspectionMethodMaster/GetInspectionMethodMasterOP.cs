using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionMethodMaster
{
    [DataContract]
    public class GetInspectionMethodMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSPECTION_METHOD_MASTER> inspMethodMaster { get; set; }


        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }


        public GetInspectionMethodMasterOP()
        {
            inspMethodMaster = new List<TB_M_INSPECTION_METHOD_MASTER>();
          
            plantMaster = new List<TB_M_PLANT_MASTER>();
        }
    }
}
