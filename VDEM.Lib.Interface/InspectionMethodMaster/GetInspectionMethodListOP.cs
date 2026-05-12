using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspectionMethodMaster
{
    [DataContract]
    public class GetInspectionMethodListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSPECTION_METHOD_MASTER> inspMethodMaster { get; set; }

        public GetInspectionMethodListOP()
        {
            inspMethodMaster = new List<TB_M_INSPECTION_METHOD_MASTER>();
        }
    }
}
